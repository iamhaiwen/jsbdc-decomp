import { Play, Square } from 'lucide-react';
import { AppShell } from '../components/AppShell';
import { PageHeader } from '../components/PageHeader';
import { useGoBack } from '../hooks/useGoBack';
import { usePronunciationStatus } from '../hooks/usePronunciationStatus';
import { pronunciation } from '../lib/pronunciation';
import { useSettings } from '../store/settings';

export function VoicePage() {
  const goBack = useGoBack();
  const status = usePronunciationStatus();
  const pronunciationType = useSettings((state) => state.pronunciationType);
  const update = useSettings((state) => state.update);

  const statusLabel =
    status.state === 'loading'
      ? '正在加载'
      : status.state === 'playing'
        ? '正在播放'
        : status.state === 'error'
          ? (status.message ?? '播放失败')
          : '就绪';

  const speakTest = () => {
    pronunciation.play('ability', pronunciationType);
  };

  return (
    <AppShell>
      <PageHeader
        title="单词发音"
        subtitle="有道在线发音"
        back
        onBack={goBack}
      />
      <div className="page">
        <section className="card">
          <div className="card__row">
            <div>
              <h2 className="card__title">有道在线发音</h2>
              <p className="card__text">
                使用与原版相同的有道 dictvoice 接口，由浏览器直接播放，不经过我们的服务器。
              </p>
            </div>
            <span className={`status-dot ${pronunciation.supported ? 'is-ok' : 'is-error'}`} />
          </div>
          <div className="voice-test-actions">
            <button type="button" className="button button--primary" onClick={speakTest}>
              <Play size={18} />
              试听 ability
            </button>
            <button
              type="button"
              className="button button--ghost"
              onClick={() => pronunciation.stop()}
            >
              <Square size={16} />
              停止
            </button>
          </div>
        </section>

        <section className="settings-section">
          <h2 className="section-title">发音类型</h2>
          <div className="voice-presets">
            <button
              type="button"
              className={`chip ${pronunciationType === 'us' ? 'is-active' : ''}`}
              onClick={() => update({ pronunciationType: 'us' })}
            >
              美音
            </button>
            <button
              type="button"
              className={`chip ${pronunciationType === 'uk' ? 'is-active' : ''}`}
              onClick={() => update({ pronunciationType: 'uk' })}
            >
              英音
            </button>
          </div>
          <p className="muted-text">
            原版默认使用美音；切换后，单词旁喇叭和自动发音都会使用对应口音。
          </p>
        </section>

        <section className="settings-section">
          <h2 className="section-title">播放诊断</h2>
          <div className="diag-list">
            <div className="diag-row">
              <span>播放引擎</span>
              <span className={pronunciation.supported ? 'diag-ok' : 'diag-error'}>
                {pronunciation.supported ? 'HTMLAudio 支持' : '不支持'}
              </span>
            </div>
            <div className="diag-row">
              <span>发音接口</span>
              <span>dict.youdao.com</span>
            </div>
            <div className="diag-row">
              <span>当前发音</span>
              <span>{pronunciationType === 'us' ? '美音（type=2）' : '英音（type=1）'}</span>
            </div>
            <div className="diag-row">
              <span>播放状态</span>
              <span className={status.state === 'error' ? 'diag-error' : undefined}>
                {statusLabel}
              </span>
            </div>
          </div>
          {!pronunciation.supported && (
            <p className="warning-text">当前浏览器不支持 HTMLAudio，无法播放在线发音。</p>
          )}
        </section>

        <p className="note">
          <strong>需要网络连接</strong>
          有道接口没有返回 CORS 头，浏览器只能直接播放，不能像原版一样把 MP3 读入本地缓存。词库和学习记录仍可离线使用，但发音需要联网。
        </p>

        <p className="note">
          <strong>听不到声音？</strong>
          检查系统音量和静音开关；确认当前网络能访问 dict.youdao.com；如果是移动浏览器，首次播放需要点击喇叭。若接口失效或返回错误，页面会给出提示。
        </p>
      </div>
    </AppShell>
  );
}
