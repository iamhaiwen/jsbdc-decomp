import type { BookMeta, DictEntry } from '../types';

const bookPromise = new Map<string, Promise<unknown>>();
const letterCache = new Map<string, Map<string, DictEntry>>();
const letterPromises = new Map<string, Promise<Map<string, DictEntry>>>();
const relationCache = new Map<number, string[]>();

const fetchJson = async <T>(url: string): Promise<T> => {
  const cached = bookPromise.get(url);
  if (cached) return cached as Promise<T>;

  const promise = fetch(url).then(async (response) => {
    if (!response.ok) throw new Error(`加载失败：${url} (${response.status})`);
    return response.json() as Promise<T>;
  });

  bookPromise.set(url, promise);
  try {
    return await promise;
  } catch (error) {
    bookPromise.delete(url);
    throw error;
  }
};

export const loadBooks = async (): Promise<BookMeta[]> =>
  fetchJson<BookMeta[]>('/data/books.json');

export const loadRelation = async (bookId: number): Promise<string[]> => {
  const cached = relationCache.get(bookId);
  if (cached) return cached;

  const data = await fetchJson<{ id: number; words: string[] }>(`/data/relations/${bookId}.json`);
  relationCache.set(bookId, data.words);
  return data.words;
};

export const loadLetter = (letter: string): Promise<Map<string, DictEntry>> => {
  const normalized = letter.toLowerCase();
  const cached = letterCache.get(normalized);
  if (cached) return Promise.resolve(cached);

  const pending = letterPromises.get(normalized);
  if (pending) return pending;

  const promise = fetchJson<DictEntry[]>(`/data/dictionary/${normalized}.json`)
    .then((entries) => {
      const map = new Map<string, DictEntry>();
      for (const entry of entries) map.set(entry.e, entry);
      letterCache.set(normalized, map);
      letterPromises.delete(normalized);
      return map;
    })
    .catch((error: unknown) => {
      letterPromises.delete(normalized);
      throw error;
    });

  letterPromises.set(normalized, promise);
  return promise;
};

export const getDictEntry = async (english: string): Promise<DictEntry | null> => {
  if (!english) return null;
  const letter = english[0].toLowerCase();
  if (!/^[a-z]$/.test(letter)) return null;
  const map = await loadLetter(letter);
  return map.get(english) ?? null;
};

export const lettersForWords = (words: string[]): string[] => {
  const letters = new Set<string>();
  for (const word of words) {
    const letter = word[0]?.toLowerCase();
    if (letter && /^[a-z]$/.test(letter)) letters.add(letter);
  }
  return [...letters];
};

export const preloadLetters = async (letters: string[], concurrency = 3): Promise<void> => {
  const queue = [...letters];
  const workers = Array.from({ length: Math.min(concurrency, queue.length) }, async () => {
    while (queue.length > 0) {
      const letter = queue.shift();
      if (!letter) break;
      try {
        await loadLetter(letter);
      } catch {
        // 预加载失败不阻塞主流程，真正用到时会再次请求
      }
    }
  });
  await Promise.all(workers);
};

export const emptyEntry = (english: string): DictEntry => ({
  e: english,
  sm: '',
  c: '',
  wg: [],
  sents: [],
  syns: [],
});
