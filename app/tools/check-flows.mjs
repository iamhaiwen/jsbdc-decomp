import { chromium } from 'playwright-core';
import path from 'node:path';

const EDGE = 'C:\\Program Files (x86)\\Microsoft\\Edge\\Application\\msedge.exe';
const BASE = process.env.BASE_URL ?? 'http://127.0.0.1:5173/';
const OUT = path.resolve(import.meta.dirname, '..', 'screenshots');

const browser = await chromium.launch({ executablePath: EDGE, headless: true });
const context = await browser.newContext({
  viewport: { width: 390, height: 844 },
  deviceScaleFactor: 2,
  isMobile: true,
  hasTouch: true,
  locale: 'zh-CN',
});
const page = await context.newPage();

page.on('console', (message) => {
  if (message.type() === 'error') console.log(`[console.error] ${message.text()}`);
});
page.on('pageerror', (error) => console.log(`[pageerror] ${error.message}`));

await page.goto(BASE, { waitUntil: 'domcontentloaded' });
await page.waitForSelector('.book-card:not(.book-card--skeleton)', { timeout: 20000 });
await page.locator('.book-card').first().click();
await page.locator('.dialog .button--primary').click();
await page.waitForSelector('.review-word', { timeout: 20000 });
const knownWord = await page.locator('.review-word').innerText();

await page.locator('.bottom-bar__item').first().click();
await page.waitForSelector('.dialog', { timeout: 5000 });
await page.locator('.dialog .button--primary').click();
await page.waitForTimeout(800);
console.log('marked known:', knownWord, '->', await page.locator('.review-word').innerText());

await page.goto(`${BASE}score`, { waitUntil: 'domcontentloaded' });
await page.waitForSelector('.score-hero__value', { timeout: 20000 });
console.log('current score:', await page.locator('.score-hero__value').innerText());
await page.screenshot({ path: path.join(OUT, '12-score-after-known.png') });

await page.goto(`${BASE}achievement`, { waitUntil: 'domcontentloaded' });
await page.waitForSelector('.panorama-tab', { timeout: 20000 });
await page.locator('.panorama-tab').nth(1).click();
await page.waitForTimeout(500);
console.log(
  'achievement count:',
  await page.locator('.word-list').nth(1).locator('.word-list__head span').first().innerText(),
);
console.log(
  'achievement words:',
  await page.locator('.word-list').nth(1).locator('.word-list__english').allInnerTexts(),
);
await page.screenshot({ path: path.join(OUT, '13-achievement-after-known.png') });

const record = await page.evaluate(async () => {
  const request = indexedDB.open('jsbdc');
  const db = await new Promise((resolve, reject) => {
    request.onsuccess = () => resolve(request.result);
    request.onerror = () => reject(request.error);
  });
  const tx = db.transaction('userWords', 'readonly');
  const store = tx.objectStore('userWords');
  const all = await new Promise((resolve, reject) => {
    const req = store.getAll();
    req.onsuccess = () => resolve(req.result);
    req.onerror = () => reject(req.error);
  });
  return all.filter((item) => item.isInTheWordBook).map((item) => ({
    english: item.english,
    level: item.rememberLevel,
  }));
});
console.log('indexeddb known records:', record);

await browser.close();
