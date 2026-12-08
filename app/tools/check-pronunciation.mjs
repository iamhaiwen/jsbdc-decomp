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

let youdaoRequests = 0;
page.on('request', (request) => {
  if (request.url().includes('dict.youdao.com')) youdaoRequests += 1;
});

await page.goto(`${BASE}voice`, { waitUntil: 'domcontentloaded' });
await page.waitForSelector('.diag-list', { timeout: 20000 });
await page.getByRole('button', { name: /试听 ability/ }).click();
await page.waitForTimeout(2500);
console.log('youdao requests:', youdaoRequests);
console.log('diagnostics:', await page.locator('.diag-row').allInnerTexts());
await page.screenshot({ path: path.join(OUT, '17-voice-pronunciation.png') });

await page.goto(BASE, { waitUntil: 'domcontentloaded' });
await page.waitForSelector('.book-card:not(.book-card--skeleton)', { timeout: 20000 });
await page.locator('.book-card').first().click();
await page.locator('.dialog .button--primary').click();
await page.waitForSelector('.review-word', { timeout: 20000 });
const before = youdaoRequests;
await page.locator('.speaker-button').click();
await page.waitForTimeout(2500);
console.log('speaker youdao requests:', youdaoRequests - before);
await page.screenshot({ path: path.join(OUT, '18-review-pronunciation.png') });

await browser.close();
