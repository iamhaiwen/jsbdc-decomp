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

const shot = async (name) => {
  await page.waitForTimeout(400);
  await page.screenshot({ path: path.join(OUT, name), fullPage: false });
  console.log(`shot ${name}`);
};

await page.goto(BASE, { waitUntil: 'domcontentloaded' });
await page.waitForSelector('.book-card:not(.book-card--skeleton)', { timeout: 20000 });
await page.locator('.book-card').first().click();
await page.locator('.dialog .button--primary').click();
await page.waitForSelector('.review-word', { timeout: 20000 });

// 认识 -> 正确
await page.locator('.review-choice--accent').first().click();
await page.waitForTimeout(400);
await page.locator('.review-choice--accent').last().click();
await page.waitForSelector('.review-word', { timeout: 5000 });
console.log('word after correct:', await page.locator('.review-word').innerText());

// 不认识 -> 下一个
await page.locator('.review-choice').first().click();
await page.waitForTimeout(300);
await page.locator('.review-choice--wide').click();
await page.waitForTimeout(500);

await page.goto(`${BASE}score`, { waitUntil: 'domcontentloaded' });
await page.waitForSelector('.score-hero__value', { timeout: 20000 });
await shot('06-score.png');

await page.goto(`${BASE}achievement`, { waitUntil: 'domcontentloaded' });
await page.waitForSelector('.panorama-tab', { timeout: 20000 });
await shot('07-achievement.png');

await page.goto(`${BASE}option`, { waitUntil: 'domcontentloaded' });
await page.waitForSelector('.setting-row', { timeout: 20000 });
await shot('08-option.png');

await page.goto(`${BASE}voice`, { waitUntil: 'domcontentloaded' });
await page.waitForSelector('.voice-presets', { timeout: 20000 });
await shot('09-voice.png');

await page.goto(`${BASE}about`, { waitUntil: 'domcontentloaded' });
await page.waitForSelector('.about-hero', { timeout: 20000 });
await shot('10-about.png');

// 持久化：刷新后仍处于同一本书
await page.goto(`${BASE}review`, { waitUntil: 'domcontentloaded' });
await page.waitForSelector('.review-word', { timeout: 20000 });
console.log('after reload:', await page.locator('.review-word').innerText());
await shot('11-review-after-reload.png');

await browser.close();
