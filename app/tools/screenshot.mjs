import { chromium } from 'playwright-core';
import path from 'node:path';
import fs from 'node:fs';

const EDGE = 'C:\\Program Files (x86)\\Microsoft\\Edge\\Application\\msedge.exe';
const BASE = process.env.BASE_URL ?? 'http://127.0.0.1:5173/';
const OUT = path.resolve(import.meta.dirname, '..', 'screenshots');
fs.mkdirSync(OUT, { recursive: true });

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
  if (message.type() === 'error' || message.type() === 'warning') {
    console.log(`[console.${message.type()}] ${message.text()}`);
  }
});
page.on('pageerror', (error) => console.log(`[pageerror] ${error.message}`));
page.on('requestfailed', (request) =>
  console.log(`[requestfailed] ${request.url()} ${request.failure()?.errorText ?? ''}`),
);

await page.goto(BASE, { waitUntil: 'domcontentloaded' });
await page.waitForSelector('.book-card:not(.book-card--skeleton)', { timeout: 20000 });
await page.screenshot({ path: path.join(OUT, '01-select-book.png'), fullPage: false });
console.log('select-book ready');

const firstBook = page.locator('.book-card:not(.book-card--skeleton)').first();
await firstBook.click();
await page.waitForSelector('.dialog', { timeout: 5000 });
await page.screenshot({ path: path.join(OUT, '02-select-confirm.png') });
await page.locator('.dialog .button--primary').click();

await page.waitForSelector('.review-word', { timeout: 20000 });
await page.waitForTimeout(500);
await page.screenshot({ path: path.join(OUT, '03-review-ask.png') });
console.log('review ready:', await page.locator('.review-word').innerText());

await page.locator('.review-choice--accent').first().click();
await page.waitForTimeout(800);
await page.screenshot({ path: path.join(OUT, '04-review-details.png') });

const play = page.locator('.review-choice--accent').last();
await play.click();
await page.waitForTimeout(1000);
await page.screenshot({ path: path.join(OUT, '05-review-next-word.png') });
console.log('next word:', await page.locator('.review-word').innerText());

await browser.close();
