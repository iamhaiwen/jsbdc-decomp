import Dexie, { type Table } from 'dexie';
import type { ScoreRecord, UserWordRecord } from './types';

class JsbdcDatabase extends Dexie {
  userWords!: Table<UserWordRecord, string>;
  scores!: Table<ScoreRecord, string>;

  constructor() {
    super('jsbdc');
    this.version(1).stores({
      userWords: 'english, isInTheWordBook, rememberLevel',
      scores: 'id, bookId, date',
    });
  }
}

export const db = new JsbdcDatabase();

export const scoreId = (bookId: number, date: string) => `${bookId}:${date}`;
