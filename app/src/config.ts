import type { AppSettings } from './types';

export const APP_TITLE = '极速背单词';
export const APP_VERSION = '1.3';
export const APP_DESCRIPTION = '基于 Windows Phone 经典版重写的极速背单词 Web 应用';

export const ACCENT = '#1B9FE0';
export const ACCENT_DARK = '#1689c4';

const MINUTE = 60 * 1000;
const HOUR = 60 * MINUTE;
const DAY = 24 * HOUR;

/** 与原版 SystemConfig.ForgetTimePoint 完全一致 */
export const FORGET_TIME_POINTS = [
  0,
  3 * MINUTE,
  7 * MINUTE,
  3 * HOUR,
  9 * HOUR,
  22 * HOUR,
  2 * DAY,
  3 * DAY,
  5 * DAY,
  7 * DAY,
  50000 * DAY,
];

export const ACHIEVEMENT_LEVEL = FORGET_TIME_POINTS.length - 2; // 9
export const NEW_WORD_REMEMBER_TIMES = 3;
export const MIN_QUEUE_WORD_COUNT = 7;
export const INCREASE_QUEUE_WORD_COUNT = 7;

/** 原版成绩系数，保留用于后续扩展 */
export const SCORE_RATIO = [0.1, 0.2, 0.3, 0.4, 0.55, 0.7, 0.8, 0.9, 1.0, 0.0];

export const DEFAULT_SETTINGS: AppSettings = {
  userBookId: 0,
  orderType: 0,
  autoPlayVoice: false,
  pronunciationType: 'us',
  showWordGroup: true,
  showSynonym: true,
  showSentence: true,
};

export const FEEDBACK_EMAIL = 'derekxu416@hotmail.com';
