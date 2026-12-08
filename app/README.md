# 极速背单词 Web

基于 2013 年 Windows Phone 版《极速背单词 免费版》逆向重写的移动端 Web / PWA。

保留原版的词库、艾宾浩斯记忆曲线、学习队列、成绩体系和主要页面流程，界面按现代手机重新设计；发音继续使用原版的有道在线接口。

![背单词页](screenshots/03-review-ask.png)

## 功能

- 12 本词书：中考、高考、四级、六级、考研、TOEFL、IELTS、GRE、新概念 1–4
- 13,710 个词条：音标、释义、同义词、词组、例句
- 原版复习算法：0/3/7 分钟、3/9/22 小时、2/3/5/7 天
- 新词连续答对 3 次进入词书，记忆等级 0–9
- 加为熟词、认识/不认识、正确/错误、下一个
- 学习成绩：今日得分、当前成绩、完成度、历史成绩
- 学习成果：待复习 / 学会 / 在学
- 顺序 / 乱序学习、自动发音、显示内容开关
- 有道在线发音：美音 / 英音、试听、自动发音
- IndexedDB 本地持久化，学习记录不上传
- PWA：可安装、离线可用、全量词库预缓存
- 移动端全面屏适配：安全区、`dvh`、底部操作栏

## 技术栈

- React 19 + TypeScript + Vite
- React Router
- Zustand（设置、UI、学习引擎）
- Dexie / IndexedDB（学习记录、成绩）
- SCSS 手写样式，无 UI 组件库
- vite-plugin-pwa / Workbox
- Playwright（页面、流程、离线验证脚本）

## 快速开始

```bash
cd app
npm install
npm run dev
```

打开终端提示的地址（默认 `http://localhost:5173`）。

生产构建与本地预览：

```bash
npm run build
npm run preview
```

## 数据重新生成

词库和素材来自上一级的 `extracted/` 目录：

```text
D:\jsbdc-decomp\
  extracted\          # XAP 解包结果
  decompiled\         # 原版反编译代码
  app\                # 本 Web 项目
```

重新生成 JSON 词库和图标素材：

```bash
npm run data
```

生成 PWA 图标：

```bash
npm run icons
```

数据输出在 `public/data/`：

```text
data/
  books.json
  dictionary/
    index.json
    a.json ... z.json
  relations/
    1.json ... 23.json
```

词库原始体积约 4.82 MB，词书关系约 0.35 MB；构建时会被 Workbox 全量预缓存。

## PWA 与部署

- `manifest.webmanifest`：应用名、图标、竖屏、standalone、快捷方式
- Service Worker 预缓存应用壳、词库和图片
- 已通过断网测试：离线可打开词库、进入背单词页、加载词典释义
- `public/_redirects` 已配置 SPA 回退，适用于 Cloudflare Pages / Netlify
- 构建产物在 `dist/`

部署到 Cloudflare Pages / Netlify 时：

```text
Build command: npm run build
Output directory: dist
```

Vercel 需要额外配置 rewrite 到 `/index.html`。

## 发音说明

使用原版相同的有道接口：

```text
https://dict.youdao.com/dictvoice?audio=ability&type=2   # 美音
https://dict.youdao.com/dictvoice?audio=ability&type=1   # 英音
```

- 浏览器用 `HTMLAudioElement` 直接播放，不需要后端
- 媒体元素播放不受 CORS 限制；实测 `readyState=4`，可以正常播放
- 有道不返回 `Access-Control-Allow-Origin`，所以**不能**用 `fetch` 读取 MP3 或缓存到 IndexedDB
- 因此发音需要联网，词库和学习记录仍可离线使用
- 如需原版那种离线发音缓存，需要加一层代理或预生成音频
- 移动端首次播放需要用户点击；自动发音会在首次交互后生效
- 有道接口不是正式公开 API，未来可能变化或限流

## 原版逻辑对应

| 原版 | Web 版 |
|---|---|
| `WordBookManager` | `src/store/engine.ts` |
| `WordQueueManager` | `engine.ensureQueue / rememberWord / forgetWord` |
| `ReviewManager` | `engine.getReviewWords / updateTodayScore` |
| `ScoreManager` | `engine.refreshScores / initScoresForBook` |
| `UserConfig` | `src/store/settings.ts` |
| `SysDataContext` / `TableUserWordEntity` | Dexie `userWords` / `scores` |
| `DictionaryManager` | `src/lib/data.ts` |
| `App.xaml` 页面导航 | React Router + 页面组件 |
| `ReviewWordPage` | `src/pages/ReviewPage.tsx` |
| `SelectBookPage` | `src/pages/SelectBookPage.tsx` |
| `ScorePage` | `src/pages/ScorePage.tsx` |
| `StudyAchievementPage` | `src/pages/AchievementPage.tsx` |
| `VoicePage` | `src/pages/VoicePage.tsx`（有道在线发音） |
| `Option` | `src/pages/OptionPage.tsx` |
| `About` | `src/pages/AboutPage.tsx` |

## 验证脚本

先启动 `npm run dev` 或 `npm run preview`，然后：

```bash
npm run check:pages          # 各页面截图
npm run check:flows          # 加为熟词、成绩、学习成果、IndexedDB
npm run check:pwa            # manifest、Service Worker、离线加载
npm run check:pronunciation  # 有道发音请求与播放诊断
```

截图输出在 `screenshots/`。

## 已知差异

- 浏览器返回/关闭由系统控制，未复刻 WP 的“确认退出”弹窗。
- 乱序排序使用稳定 FNV 哈希，原版使用 SHA1 前两个字节；排序结果不同，但语义一致。
- 有道发音改为浏览器直接播放，不再把 MP3 缓存到本地。
- 整本发音下载功能未移植（需要代理才能读取 MP3）。
- 原版 AdDuplex 广告、应用商店评价、付费版入口未移植。

## 说明

- 本项目为非官方个人重写版，仅用于学习与交流；原版词库和素材版权归原作者 DerekXu 所有。
- 学习记录保存在浏览器 IndexedDB，清除浏览器数据会丢失进度。
