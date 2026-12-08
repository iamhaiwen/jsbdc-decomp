export interface BookMeta {
  id: number;
  name: string;
  count: number;
}

export interface BookDetail extends BookMeta {
  learningCount: number;
  learnedCount: number;
  isCurrent: boolean;
}

export type WordPair = [string, string];

export interface DictEntry {
  e: string;
  sm: string;
  c: string;
  wg: WordPair[];
  sents: WordPair[];
  syns: WordPair[];
}

export interface UserWordRecord {
  english: string;
  rememberLevel: number;
  rememberTimes: number;
  startRememberingAt: number;
  lastRememberingAt: number;
  isInTheWordBook: boolean;
  rememberCounter: number;
  notRememberCounter: number;
}

export interface ScoreRecord {
  id: string;
  bookId: number;
  date: string;
  score: number;
}

export type PronunciationType = 'us' | 'uk';

export interface AppSettings {
  userBookId: number;
  orderType: 0 | 1;
  autoPlayVoice: boolean;
  pronunciationType: PronunciationType;
  showWordGroup: boolean;
  showSynonym: boolean;
  showSentence: boolean;
}
