import { XMLParser } from 'fast-xml-parser';
import fs from 'node:fs';
import path from 'node:path';

const APP_ROOT = path.resolve(import.meta.dirname, '..');
const SOURCE_ROOT = path.resolve(APP_ROOT, '..', 'extracted');
const OUT_ROOT = path.resolve(APP_ROOT, 'public');
const DATA_ROOT = path.join(OUT_ROOT, 'data');
const ASSET_ROOT = path.join(OUT_ROOT, 'assets');

const BOOKS = [
  { id: 1, name: '中考词汇' },
  { id: 2, name: '高考词汇' },
  { id: 4, name: '全国大学英语四级' },
  { id: 6, name: '全国大学英语六级' },
  { id: 7, name: '研究生入学考试' },
  { id: 21, name: 'TOFEL' },
  { id: 22, name: 'IELTS' },
  { id: 23, name: 'GRE' },
  { id: 11, name: '新概念英语1' },
  { id: 12, name: '新概念英语2' },
  { id: 13, name: '新概念英语3' },
  { id: 14, name: '新概念英语4' },
];

const ASSETS = [
  'Images/app-remove.png',
  'Images/achievement.png',
  'Images/score.png',
  'Images/selectbook.png',
  'Images/book-library.png',
  'Images/voice-check.png',
  'Images/voice-download.png',
  'Images/voice-no.png',
  'Images/voice-yes.png',
  'Images/nav-incorrect.png',
  'Images/nav-next.png',
  'Images/nav-no.png',
  'Images/nav-right.png',
  'Images/nav-yes.png',
  'Images/congratulation.png',
  'Images/option.png',
  'Images/feedback-Mail.png',
  'Images/feedback-Star.png',
  'Background.png',
  'SplashScreenImage.jpg',
  'ApplicationIcon.png',
];

const parser = new XMLParser({
  ignoreAttributes: true,
  trimValues: true,
  parseTagValue: false,
  parseAttributeValue: false,
  isArray: (_name, jpath) =>
    jpath === 'Words.W' ||
    jpath === 'WGS.WG' ||
    jpath === 'Sents.Sent' ||
    jpath === 'Syns.Syn' ||
    jpath === 'BookWords.E',
});

const text = (value) => {
  if (value === null || value === undefined) return '';
  if (typeof value === 'string') return value.trim();
  if (typeof value === 'number' || typeof value === 'boolean') return String(value);
  if (typeof value === 'object' && '#text' in value) return String(value['#text']).trim();
  return '';
};

const toArray = (value) => {
  if (value === null || value === undefined || value === '') return [];
  return Array.isArray(value) ? value : [value];
};

const ensureDir = (dir) => fs.mkdirSync(dir, { recursive: true });

const writeJson = (file, value) => {
  ensureDir(path.dirname(file));
  fs.writeFileSync(file, JSON.stringify(value));
};

const convertDictionary = (letter) => {
  const source = path.join(SOURCE_ROOT, 'words', 'dictionary', `${letter}.xml`);
  const xml = fs.readFileSync(source, 'utf8');
  const doc = parser.parse(xml);
  const entries = [];
  const seen = new Set();
  let duplicates = 0;

  for (const word of toArray(doc?.Words?.W)) {
    const english = text(word?.E);
    if (!english) continue;
    if (seen.has(english)) {
      duplicates += 1;
      continue;
    }
    seen.add(english);
    entries.push({
      e: english,
      sm: text(word?.SM),
      c: text(word?.C),
      wg: toArray(word?.WGS?.WG).map((item) => [text(item?.E), text(item?.C)]),
      sents: toArray(word?.Sents?.Sent).map((item) => [text(item?.E), text(item?.C)]),
      syns: toArray(word?.Syns?.Syn).map((item) => [text(item?.E), text(item?.C)]),
    });
  }

  writeJson(path.join(DATA_ROOT, 'dictionary', `${letter}.json`), entries);
  return { letter, count: entries.length, duplicates };
};

const convertRelation = (book) => {
  const source = path.join(SOURCE_ROOT, 'words', 'relation', `${book.id}.xml`);
  const xml = fs.readFileSync(source, 'utf8');
  const doc = parser.parse(xml);
  const words = toArray(doc?.BookWords?.E)
    .map((item) => text(item))
    .filter(Boolean);
  writeJson(path.join(DATA_ROOT, 'relations', `${book.id}.json`), { id: book.id, words });
  return { ...book, count: words.length };
};

const copyAssets = () => {
  ensureDir(ASSET_ROOT);
  for (const relative of ASSETS) {
    const source = path.join(SOURCE_ROOT, relative);
    if (!fs.existsSync(source)) {
      console.warn(`missing asset: ${relative}`);
      continue;
    }
    const target = path.join(ASSET_ROOT, path.basename(relative));
    fs.copyFileSync(source, target);
  }
};

const main = () => {
  ensureDir(DATA_ROOT);
  const letters = 'abcdefghijklmnopqrstuvwxyz'.split('');
  const dictionaryStats = letters.map(convertDictionary);
  const totalWords = dictionaryStats.reduce((sum, item) => sum + item.count, 0);
  const duplicates = dictionaryStats.reduce((sum, item) => sum + item.duplicates, 0);

  const books = BOOKS.map(convertRelation);
  writeJson(path.join(DATA_ROOT, 'books.json'), books);
  writeJson(path.join(DATA_ROOT, 'dictionary', 'index.json'), {
    total: totalWords,
    letters: dictionaryStats.map(({ letter, count }) => ({ letter, count })),
  });

  copyAssets();

  console.log(`dictionary: ${totalWords} words (${duplicates} duplicates skipped)`);
  console.table(books);
  const sizes = {};
  for (const dir of ['dictionary', 'relations']) {
    const full = path.join(DATA_ROOT, dir);
    sizes[dir] = fs
      .readdirSync(full)
      .reduce((sum, name) => sum + fs.statSync(path.join(full, name)).size, 0);
  }
  sizes.books = fs.statSync(path.join(DATA_ROOT, 'books.json')).size;
  console.table(
    Object.fromEntries(
      Object.entries(sizes).map(([key, bytes]) => [key, `${(bytes / 1024 / 1024).toFixed(2)} MB`]),
    ),
  );
};

main();
