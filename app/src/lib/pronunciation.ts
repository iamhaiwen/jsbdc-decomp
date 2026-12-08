import { showToast } from '../store/ui';
import type { PronunciationType } from '../types';

export type PronunciationState = 'idle' | 'loading' | 'playing' | 'error';

export interface PronunciationStatus {
  state: PronunciationState;
  message?: string;
}

type Listener = () => void;

const YOUDAO_BASE = 'https://dict.youdao.com/dictvoice';

class PronunciationService {
  readonly supported = typeof Audio !== 'undefined';

  private audio: HTMLAudioElement | null = null;
  private listeners = new Set<Listener>();
  private status: PronunciationStatus = { state: 'idle' };
  private token = 0;
  private silent = false;

  subscribeStatus = (listener: Listener) => {
    this.listeners.add(listener);
    return () => this.listeners.delete(listener);
  };

  getStatusSnapshot = () => this.status;

  private setStatus(status: PronunciationStatus) {
    this.status = status;
    for (const listener of this.listeners) listener();
  }

  private ensureAudio = () => {
    if (this.audio) return this.audio;

    const audio = new Audio();
    audio.preload = 'auto';
    audio.addEventListener('ended', () => this.setStatus({ state: 'idle' }));
    audio.addEventListener('error', () => {
      if (this.status.state === 'loading' || this.status.state === 'playing') {
        this.fail(new Error('有道发音加载失败'), this.silent);
      }
    });
    this.audio = audio;
    return audio;
  };

  getUrl = (word: string, type: PronunciationType = 'us') =>
    `${YOUDAO_BASE}?audio=${encodeURIComponent(word)}&type=${type === 'uk' ? '1' : '2'}`;

  play = (
    word: string,
    type: PronunciationType = 'us',
    options: { silent?: boolean } = {},
  ): boolean => {
    if (!this.supported) {
      this.setStatus({ state: 'error', message: '当前浏览器不支持音频播放' });
      if (!options.silent) showToast('当前浏览器不支持音频播放', 'error');
      return false;
    }

    const value = word.trim();
    if (!value) return false;

    const audio = this.ensureAudio();
    const token = ++this.token;
    this.silent = options.silent ?? false;
    this.setStatus({ state: 'loading' });

    try {
      audio.pause();
      audio.src = this.getUrl(value, type);
      audio.load();

      audio
        .play()
        .then(() => {
          if (token === this.token) this.setStatus({ state: 'playing' });
        })
        .catch((error: unknown) => {
          if (token !== this.token) return;
          if (error instanceof DOMException && error.name === 'AbortError') return;
          this.fail(error, this.silent);
        });

      return true;
    } catch (error) {
      this.fail(error, this.silent);
      return false;
    }
  };

  private fail(error: unknown, silent: boolean) {
    if (this.status.state === 'error') return;

    const name = error instanceof DOMException ? error.name : '';
    let message = '有道发音加载失败，请检查网络连接';

    if (name === 'NotAllowedError') {
      message = '浏览器阻止了播放，请再次点击喇叭';
    } else if (name === 'NotSupportedError') {
      message = '浏览器不支持该音频格式';
    } else if (name === 'NetworkError') {
      message = '有道发音加载失败，请检查网络连接';
    }

    this.setStatus({ state: 'error', message });
    if (!silent) showToast(message, 'error');
  }

  stop = () => {
    if (!this.supported) return;
    this.token += 1;
    if (this.audio) {
      this.audio.pause();
      this.audio.removeAttribute('src');
      this.audio.load();
    }
    this.setStatus({ state: 'idle' });
  };
}

export const pronunciation = new PronunciationService();
