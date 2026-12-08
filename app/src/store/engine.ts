import { create } from 'zustand';
import {
  ACHIEVEMENT_LEVEL,
  FORGET_TIME_POINTS,
  INCREASE_QUEUE_WORD_COUNT,
  MIN_QUEUE_WORD_COUNT,
  NEW_WORD_REMEMBER_TIMES,
} from '../config';
import { db, scoreId } from '../db';
import { lettersForWords, loadBooks, loadRelation, preloadLetters } from '../lib/data';
import { dateKey, previousDateKey } from '../lib/date';
import { stableOrderRandom } from '../lib/hash';
import type { BookDetail, BookMeta, ScoreRecord, UserWordRecord } from '../types';
import { useSettings } from './settings';
import { showToast } from './ui';

export type EngineStatus = 'idle' | 'loading' | 'ready' | 'error';

interface EngineState {
  status: EngineStatus;
  loadMessage: string;
  error: string | null;
  books: BookMeta[];
  currentBook: BookMeta | null;
  words: Record<string, UserWordRecord>;
  wordOrder: string[];
  queue: string[];
  currentWord: string | null;
  scores: ScoreRecord[];
  todayScore: number;
  currentScore: number;
  completedRatio: number;
  revision: number;
  busy: boolean;

  init: () => Promise<void>;
  loadBook: (bookId: number) => Promise<void>;
  selectBook: (bookId: number) => Promise<void>;
  ensureQueue: () => Promise<void>;
  resetQueue: () => Promise<void>;
  rememberWord: () => Promise<void>;
  forgetWord: () => Promise<void>;
  completeRememberWord: () => Promise<void>;
  clearRecords: () => Promise<void>;
  refreshScores: () => Promise<void>;
  updateTodayScore: () => Promise<void>;
  saveQueue: () => void;
  loadBookDetails: () => Promise<BookDetail[]>;
  getReviewWords: () => UserWordRecord[];
  getAchievementWords: () => UserWordRecord[];
  getLearningWords: () => UserWordRecord[];
}

const queueKey = (bookId: number) => `jsbdc-queue:${bookId}`;

const readQueue = (bookId: number): string[] => {
  try {
    const raw = localStorage.getItem(queueKey(bookId));
    if (!raw) return [];
    const parsed = JSON.parse(raw);
    return Array.isArray(parsed) ? parsed.filter((item): item is string => typeof item === 'string') : [];
  } catch {
    return [];
  }
};

const persistQueue = (bookId: number, queue: string[]) => {
  try {
    localStorage.setItem(queueKey(bookId), JSON.stringify(queue));
  } catch {
    // localStorage 不可用时忽略
  }
};

const createRecord = (english: string, now = Date.now()): UserWordRecord => ({
  english,
  rememberLevel: 0,
  rememberTimes: 0,
  startRememberingAt: now,
  lastRememberingAt: now,
  isInTheWordBook: false,
  rememberCounter: 0,
  notRememberCounter: 0,
});

const computeCurrentScore = (words: Record<string, UserWordRecord>): number => {
  let levelSum = 0;
  let inBook = 0;
  for (const word of Object.values(words)) {
    levelSum += word.rememberLevel;
    if (word.isInTheWordBook) inBook += 1;
  }
  return (levelSum + inBook) * 0.1;
};

const advanceRememberLevel = (record: UserWordRecord) => {
  const elapsed = Date.now() - record.startRememberingAt;
  for (
    let level = record.rememberLevel + 1;
    level < FORGET_TIME_POINTS.length && elapsed > FORGET_TIME_POINTS[level];
    level += 1
  ) {
    record.rememberLevel = level;
  }
};

const addToWordBook = (record: UserWordRecord) => {
  record.isInTheWordBook = true;
  record.startRememberingAt = Date.now();
  record.rememberLevel = 0;
};

const insertAt = (list: string[], index: number, value: string) => {
  const safeIndex = Math.min(Math.max(index, 0), list.length);
  list.splice(safeIndex, 0, value);
};

const sortScoresDesc = (records: ScoreRecord[]) =>
  [...records].sort((left, right) => right.date.localeCompare(left.date));

const computeTodayScore = (scores: ScoreRecord[]) =>
  scores.length >= 2 ? scores[0].score - scores[1].score : (scores[0]?.score ?? 0);

const initScoresForBook = async (bookId: number, currentScore: number) => {
  const today = dateKey();
  let records = await db.scores.where('bookId').equals(bookId).toArray();
  records.sort((left, right) => left.date.localeCompare(right.date));

  if (records.length === 0) {
    const yesterday = previousDateKey();
    records.push({
      id: scoreId(bookId, yesterday),
      bookId,
      date: yesterday,
      score: 0,
    });
  }

  const todayRecord = records.find((record) => record.date === today);
  const toSave: ScoreRecord[] = [];

  if (todayRecord) {
    todayRecord.score = currentScore;
    toSave.push(todayRecord);
  } else {
    const latest = records[records.length - 1];
    latest.score = currentScore;
    const newToday: ScoreRecord = {
      id: scoreId(bookId, today),
      bookId,
      date: today,
      score: currentScore,
    };
    records.push(newToday);
    toSave.push(latest, newToday);
  }

  await db.scores.bulkPut(toSave);
  const scores = sortScoresDesc(records);
  return { scores, todayScore: computeTodayScore(scores) };
};

let initPromise: Promise<void> | null = null;

export const useEngine = create<EngineState>()((set, get) => ({
  status: 'idle',
  loadMessage: '正在启动',
  error: null,
  books: [],
  currentBook: null,
  words: {},
  wordOrder: [],
  queue: [],
  currentWord: null,
  scores: [],
  todayScore: 0,
  currentScore: 0,
  completedRatio: 0,
  revision: 0,
  busy: false,

  init: async () => {
    if (initPromise) return initPromise;

    initPromise = (async () => {
      const startedAt = Date.now();
      set({ status: 'loading', loadMessage: '正在加载词库...', error: null });

      try {
        const books = await loadBooks();
        set({ books });

        const bookId = useSettings.getState().userBookId;
        if (bookId !== 0) {
          set({ loadMessage: '正在加载学习记录...' });
          await get().loadBook(bookId);
        } else {
          set({
            currentBook: null,
            words: {},
            wordOrder: [],
            queue: [],
            currentWord: null,
            scores: [],
            todayScore: 0,
            currentScore: 0,
            completedRatio: 0,
          });
        }

        const elapsed = Date.now() - startedAt;
        if (elapsed < 700) {
          await new Promise((resolve) => window.setTimeout(resolve, 700 - elapsed));
        }

        set({ status: 'ready', loadMessage: '准备就绪' });
      } catch (error) {
        initPromise = null;
        const message = error instanceof Error ? error.message : '初始化失败';
        set({ status: 'error', error: message });
        showToast(message, 'error');
      }
    })();

    return initPromise;
  },

  loadBook: async (bookId) => {
    const book = get().books.find((item) => item.id === bookId);
    if (!book) {
      useSettings.getState().update({ userBookId: 0 });
      set({ currentBook: null, words: {}, wordOrder: [], queue: [], currentWord: null });
      return;
    }

    set({ loadMessage: `正在加载 ${book.name}...` });

    const relation = await loadRelation(bookId);
    const existing = await db.userWords.bulkGet(relation);
    const now = Date.now();
    const words: Record<string, UserWordRecord> = {};

    relation.forEach((english, index) => {
      words[english] = existing[index] ?? createRecord(english, now);
    });

    const currentScore = computeCurrentScore(words);
    const { scores, todayScore } = await initScoresForBook(bookId, currentScore);
    const queue = readQueue(bookId).filter((english) => Boolean(words[english]));

    set({
      currentBook: book,
      words,
      wordOrder: relation,
      queue,
      currentWord: queue[0] ?? null,
      scores,
      todayScore,
      currentScore,
      completedRatio: book.count > 0 ? (currentScore / book.count) * 100 : 0,
      revision: get().revision + 1,
    });

    await get().ensureQueue();

    void preloadLetters(lettersForWords(relation));
  },

  selectBook: async (bookId) => {
    useSettings.getState().update({ userBookId: bookId });
    try {
      localStorage.removeItem(queueKey(bookId));
    } catch {
      // ignore
    }
    await get().loadBook(bookId);
  },

  ensureQueue: async () => {
    const { words, wordOrder } = get();
    if (!get().currentBook) return;

    const queue = [...get().queue];
    const queued = new Set(queue);
    const now = Date.now();
    const settings = useSettings.getState();

    // 与原版 GetNextWord 一致：队列低于 7 时一次性补 7 个；
    // 有到期复习词就优先复习词，否则补新词。
    if (queue.length < MIN_QUEUE_WORD_COUNT) {
      const reviewWords = wordOrder
        .map((english) => words[english])
        .filter(
          (word) =>
            word.isInTheWordBook &&
            word.rememberLevel <= ACHIEVEMENT_LEVEL &&
            now - word.startRememberingAt > FORGET_TIME_POINTS[word.rememberLevel + 1] &&
            !queued.has(word.english),
        )
        .sort((left, right) => left.rememberLevel - right.rememberLevel);

      if (reviewWords.length > 0) {
        for (const word of reviewWords.slice(0, INCREASE_QUEUE_WORD_COUNT)) {
          queue.push(word.english);
          queued.add(word.english);
        }
      } else {
        const newWords = wordOrder
          .map((english) => words[english])
          .filter((word) => !word.isInTheWordBook && !queued.has(word.english));

        if (settings.orderType === 1) {
          newWords.sort(
            (left, right) =>
              stableOrderRandom(left.english) - stableOrderRandom(right.english),
          );
        }

        for (const word of newWords.slice(0, INCREASE_QUEUE_WORD_COUNT)) {
          queue.push(word.english);
          queued.add(word.english);
        }
      }
    }

    set({ queue, currentWord: queue[0] ?? null });
    const book = get().currentBook;
    if (book) persistQueue(book.id, queue);
  },

  resetQueue: async () => {
    const book = get().currentBook;
    if (!book) return;
    set({ queue: [], currentWord: null });
    await get().ensureQueue();
  },

  rememberWord: async () => {
    if (get().busy) return;
    const { currentWord, queue, words } = get();
    if (!currentWord) return;

    set({ busy: true });
    try {
      const record = { ...words[currentWord] };
      const rest = queue.slice(1);

      if (record.isInTheWordBook) {
        advanceRememberLevel(record);
      } else {
        record.rememberTimes += 1;
        if (record.rememberTimes < NEW_WORD_REMEMBER_TIMES) {
          insertAt(rest, record.rememberTimes + 2, record.english);
        } else {
          addToWordBook(record);
        }
      }

      record.rememberCounter += 1;
      record.lastRememberingAt = Date.now();
      await db.userWords.put(record);

      set({
        words: { ...get().words, [record.english]: record },
        queue: rest,
        revision: get().revision + 1,
      });

      await get().ensureQueue();
      await get().updateTodayScore();
    } catch (error) {
      showToast(error instanceof Error ? error.message : '保存失败', 'error');
    } finally {
      set({ busy: false });
    }
  },

  forgetWord: async () => {
    if (get().busy) return;
    const { currentWord, queue, words } = get();
    if (!currentWord) return;

    set({ busy: true });
    try {
      const record = { ...words[currentWord] };
      const rest = queue.slice(1);

      record.rememberTimes = 0;
      record.rememberLevel = 0;
      record.isInTheWordBook = false;
      record.notRememberCounter += 1;
      record.lastRememberingAt = Date.now();
      insertAt(rest, 2, record.english);

      await db.userWords.put(record);

      set({
        words: { ...get().words, [record.english]: record },
        queue: rest,
        revision: get().revision + 1,
      });

      await get().ensureQueue();
      await get().updateTodayScore();
    } catch (error) {
      showToast(error instanceof Error ? error.message : '保存失败', 'error');
    } finally {
      set({ busy: false });
    }
  },

  completeRememberWord: async () => {
    if (get().busy) return;
    const { currentWord, queue, words } = get();
    if (!currentWord) return;

    set({ busy: true });
    try {
      const record = { ...words[currentWord] };
      const rest = queue.slice(1);

      if (!record.isInTheWordBook) {
        record.isInTheWordBook = true;
        record.startRememberingAt = Date.now();
      }
      record.rememberLevel = ACHIEVEMENT_LEVEL;
      record.rememberCounter += 1;
      record.lastRememberingAt = Date.now();

      await db.userWords.put(record);

      set({
        words: { ...get().words, [record.english]: record },
        queue: rest,
        revision: get().revision + 1,
      });

      await get().ensureQueue();
      await get().updateTodayScore();
    } catch (error) {
      showToast(error instanceof Error ? error.message : '保存失败', 'error');
    } finally {
      set({ busy: false });
    }
  },

  clearRecords: async () => {
    if (get().busy) return;
    set({ busy: true });
    try {
      await db.userWords.toCollection().modify({
        isInTheWordBook: false,
        rememberLevel: 0,
        rememberTimes: 0,
      });

      const book = get().currentBook;
      if (book) {
        try {
          localStorage.removeItem(queueKey(book.id));
        } catch {
          // ignore
        }
        await get().loadBook(book.id);
      } else {
        set({ queue: [], currentWord: null });
      }

      showToast('清除学习记录成功', 'success');
    } catch (error) {
      showToast(error instanceof Error ? error.message : '清除失败', 'error');
    } finally {
      set({ busy: false });
    }
  },

  refreshScores: async () => {
    const { currentBook, words } = get();
    if (!currentBook) return;

    const currentScore = computeCurrentScore(words);
    const { scores, todayScore } = await initScoresForBook(currentBook.id, currentScore);
    set({
      scores,
      todayScore,
      currentScore,
      completedRatio:
        currentBook.count > 0 ? (currentScore / currentBook.count) * 100 : 0,
    });
  },

  updateTodayScore: async () => {
    const { currentBook, words } = get();
    if (!currentBook) return;

    const currentScore = computeCurrentScore(words);
    const today = dateKey();
    const id = scoreId(currentBook.id, today);
    const existing = await db.scores.get(id);

    if (!existing) {
      await get().refreshScores();
      return;
    }

    await db.scores.put({ ...existing, score: currentScore });
    const records = await db.scores.where('bookId').equals(currentBook.id).toArray();
    const scores = sortScoresDesc(records);

    set({
      scores,
      todayScore: computeTodayScore(scores),
      currentScore,
      completedRatio:
        currentBook.count > 0 ? (currentScore / currentBook.count) * 100 : 0,
    });
  },

  saveQueue: () => {
    const { currentBook, queue } = get();
    if (currentBook) persistQueue(currentBook.id, queue);
  },

  loadBookDetails: async () => {
    const { books } = get();
    const allRecords = await db.userWords.toArray();
    const records = new Map(allRecords.map((record) => [record.english, record]));
    const currentId = useSettings.getState().userBookId;

    const relations = await Promise.all(books.map((book) => loadRelation(book.id)));

    return books.map((book, index) => {
      let learningCount = 0;
      let learnedCount = 0;

      for (const english of relations[index]) {
        const record = records.get(english);
        if (!record) continue;
        if (record.isInTheWordBook && record.rememberLevel !== ACHIEVEMENT_LEVEL) {
          learningCount += 1;
        }
        if (record.rememberLevel === ACHIEVEMENT_LEVEL) {
          learnedCount += 1;
        }
      }

      return {
        ...book,
        learningCount,
        learnedCount,
        isCurrent: currentId === book.id,
      };
    });
  },

  getReviewWords: () => {
    const { words } = get();
    const now = Date.now();
    return Object.values(words)
      .filter(
        (word) =>
          word.isInTheWordBook &&
          word.rememberLevel <= ACHIEVEMENT_LEVEL &&
          now - word.startRememberingAt > FORGET_TIME_POINTS[word.rememberLevel + 1],
      )
      .sort((left, right) => left.rememberLevel - right.rememberLevel);
  },

  getAchievementWords: () => {
    const { words } = get();
    return Object.values(words).filter(
      (word) => word.rememberLevel === ACHIEVEMENT_LEVEL,
    );
  },

  getLearningWords: () => {
    const { words } = get();
    return Object.values(words)
      .filter(
        (word) =>
          word.isInTheWordBook && word.rememberLevel !== ACHIEVEMENT_LEVEL,
      )
      .sort((left, right) => right.rememberLevel - left.rememberLevel);
  },
}));
