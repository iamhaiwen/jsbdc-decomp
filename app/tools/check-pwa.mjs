import { chromium } from 'playwright-core';
import path from 'node:path';

const EDGE = 'C:\\Program Files (x86)\\Microsoft\\Edge\\Application\\msedge.exe';
const BASE = process.env.BASE_URL ?? 'http://127.0.0.1:4173/';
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

const manifest = await page.evaluate(async () => {
  const link = document.querySelector('link[rel="manifest"]');
  if (!link) return null;
  const response = await fetch(link.href);
  return { href: link.href, status: response.status, body: await response.json() };
});
console.log('manifest:', manifest?.href, manifest?.status, manifest?.body?.icons?.length, 'icons');

await page.evaluate(async () => {
  await navigator.serviceWorker.ready;
});
await page.reload({ waitUntil: 'domcontentloaded' });
await page.waitForFunction(() => Boolean(navigator.serviceWorker.controller), { timeout: 20000 });
await page.waitForSelector('.book-card:not(.book-card--skeleton)', { timeout: 20000 });

const cacheInfo = await page.evaluate(async () => {
  const names = await caches.keys();
  const results = {};
  for (const name of names) {
    const cache = await caches.open(name);
    const keys = await cache.keys();
    results[name] = keys.length;
  }
  const cache = await caches.open(names[0]);
  const keys = await cache.keys();
  const sampleKeys = keys.slice(0, 8).map((request) => request.url);
  const dataHit = keys.some((request) => request.url.endsWith('/data/dictionary/a.json'));
  const shellHit = keys.some((request) => request.url.endsWith('/index.html'));
  return {
    names,
    results,
    controlled: Boolean(navigator.serviceWorker.controller),
    sampleKeys,
    dataHit,
    shellHit,
  };
});
console.log('cache:', JSON.stringify(cacheInfo));

await context.setOffline(true);
await page.reload({ waitUntil: 'domcontentloaded' });
await page.waitForSelector('.book-card:not(.book-card--skeleton)', { timeout: 20000 });
await page.screenshot({ path: path.join(OUT, '14-offline-select-book.png') });
console.log('offline select book loaded');

await page.locator('.book-card').first().click();
await page.locator('.dialog .button--primary').click();
await page.waitForSelector('.review-word', { timeout: 20000 });
await page.waitForTimeout(1200);
await page.screenshot({ path: path.join(OUT, '15-offline-review.png') });
console.log('offline review loaded:', await page.locator('.review-word').innerText());

await page.locator('.review-choice--accent').first().click();
await page.waitForSelector('.detail-chinese', { timeout: 10000 });
console.log('offline dictionary:', await page.locator('.detail-chinese').innerText());
await page.screenshot({ path: path.join(OUT, '16-offline-details.png') });

await browser.close();
