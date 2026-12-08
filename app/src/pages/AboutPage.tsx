import { Download, Mail } from 'lucide-react';
import { AppShell } from '../components/AppShell';
import { PageHeader } from '../components/PageHeader';
import { APP_TITLE, APP_VERSION, FEEDBACK_EMAIL } from '../config';
import { useGoBack } from '../hooks/useGoBack';
import { useInstallPrompt } from '../hooks/useInstallPrompt';

export function AboutPage() {
  const goBack = useGoBack();
  const { canInstall, installed, install } = useInstallPrompt();

  const feedback = () => {
    const subject = encodeURIComponent(`${APP_TITLE} Web ${APP_VERSION} 反馈`);
    window.location.href = `mailto:${FEEDBACK_EMAIL}?subject=${subject}`;
  };

  return (
    <AppShell>
      <PageHeader title="关于" back onBack={goBack} />
      <div className="page">
        <div className="about-hero">
          <div className="about-logo">
            <img src="/assets/Background.png" alt="" draggable={false} />
          </div>
          <h2 className="about-title">{APP_TITLE}</h2>
          <p className="about-version">Web 版 · 原版 {APP_VERSION}</p>
        </div>

        <p className="about-lead">
          学习英语是长期过程，如不坚持，本应用对您的帮助甚微。
        </p>
        <p className="about-text">
          本应用基于 2013 年 Windows Phone 版《极速背单词 免费版》逆向重写，保留原版的词库、记忆曲线、学习队列和成绩体系，并适配现代手机浏览器与 PWA。
        </p>

        <div className="about-facts">
          <div className="about-fact">
            <span className="about-fact__value">12</span>
            <span className="about-fact__label">本词书</span>
          </div>
          <div className="about-fact">
            <span className="about-fact__value">13,710</span>
            <span className="about-fact__label">个词条</span>
          </div>
          <div className="about-fact">
            <span className="about-fact__value">离线</span>
            <span className="about-fact__label">PWA 可用</span>
          </div>
        </div>

        <div className="about-actions">
          <button type="button" className="button button--primary" onClick={feedback}>
            <Mail size={18} />
            反馈意见
          </button>
          {canInstall && (
            <button type="button" className="button button--ghost" onClick={() => void install()}>
              <Download size={18} />
              安装到主屏幕
            </button>
          )}
          {installed && <span className="badge">已安装</span>}
        </div>

        <p className="about-footnote">
          原版作者：DerekXu · 本版本为非官方个人重写版，仅用于学习与交流。
          学习记录与设置仅保存在本机浏览器中，不会上传。
        </p>
      </div>
    </AppShell>
  );
}
