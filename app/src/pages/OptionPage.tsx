import { ChevronRight } from 'lucide-react';
import { useNavigate } from 'react-router-dom';
import { AppShell } from '../components/AppShell';
import { PageHeader } from '../components/PageHeader';
import { Segmented } from '../components/Segmented';
import { Toggle } from '../components/Toggle';
import { APP_VERSION } from '../config';
import { useGoBack } from '../hooks/useGoBack';
import { useEngine } from '../store/engine';
import { useSettings } from '../store/settings';
import { confirmDialog } from '../store/ui';

export function OptionPage() {
  const navigate = useNavigate();
  const goBack = useGoBack();
  const autoPlayVoice = useSettings((state) => state.autoPlayVoice);
  const showWordGroup = useSettings((state) => state.showWordGroup);
  const showSynonym = useSettings((state) => state.showSynonym);
  const showSentence = useSettings((state) => state.showSentence);
  const orderType = useSettings((state) => state.orderType);
  const update = useSettings((state) => state.update);

  const busy = useEngine((state) => state.busy);
  const resetQueue = useEngine((state) => state.resetQueue);
  const clearRecords = useEngine((state) => state.clearRecords);

  const handleClear = async () => {
    const confirmed = await confirmDialog({
      title: '提示',
      message:
        '清除学习记录将清除您所有的学习记录，导致当前的学习进度丢失，确认清除吗？',
      confirmText: '清除',
      danger: true,
    });
    if (confirmed) await clearRecords();
  };

  return (
    <AppShell>
      <PageHeader title="设置" back onBack={goBack} />
      <div className="page">
        <section className="settings-section">
          <h2 className="section-title">学习</h2>
          <div className="setting-row">
            <div>
              <h3 className="setting-row__title">自动发音</h3>
              <p className="setting-row__desc">显示新单词时自动朗读</p>
            </div>
            <Toggle
              checked={autoPlayVoice}
              onChange={(checked) => update({ autoPlayVoice: checked })}
              label="自动发音"
            />
          </div>

          <div className="setting-row setting-row--stack">
            <div>
              <h3 className="setting-row__title">单词学习排序方式</h3>
              <p className="setting-row__desc">切换后会重新生成学习队列</p>
            </div>
            <Segmented
              label="单词学习排序方式"
              value={orderType}
              options={[
                { value: 0, label: '顺序学习' },
                { value: 1, label: '乱序学习' },
              ]}
              onChange={(value) => {
                update({ orderType: value as 0 | 1 });
                void resetQueue();
              }}
            />
          </div>
        </section>

        <section className="settings-section">
          <h2 className="section-title">显示内容</h2>
          <div className="setting-row">
            <div>
              <h3 className="setting-row__title">同义词</h3>
              <p className="setting-row__desc">在释义下方显示同义词</p>
            </div>
            <Toggle
              checked={showSynonym}
              onChange={(checked) => update({ showSynonym: checked })}
              label="显示同义词"
            />
          </div>
          <div className="setting-row">
            <div>
              <h3 className="setting-row__title">词组</h3>
              <p className="setting-row__desc">显示该单词的常见词组</p>
            </div>
            <Toggle
              checked={showWordGroup}
              onChange={(checked) => update({ showWordGroup: checked })}
              label="显示词组"
            />
          </div>
          <div className="setting-row">
            <div>
              <h3 className="setting-row__title">例句</h3>
              <p className="setting-row__desc">显示第一条例句和翻译</p>
            </div>
            <Toggle
              checked={showSentence}
              onChange={(checked) => update({ showSentence: checked })}
              label="显示例句"
            />
          </div>
        </section>

        <section className="settings-section">
          <h2 className="section-title">发音</h2>
          <button type="button" className="setting-row setting-row--button" onClick={() => navigate('/voice')}>
            <div>
              <h3 className="setting-row__title">发音设置</h3>
              <p className="setting-row__desc">选择系统语音、调整语速</p>
            </div>
            <ChevronRight size={20} className="muted-icon" />
          </button>
        </section>

        <section className="settings-section">
          <h2 className="section-title">数据</h2>
          <button
            type="button"
            className="button button--danger button--block"
            disabled={busy}
            onClick={() => void handleClear()}
          >
            清除学习记录
          </button>
        </section>

        <p className="version-text">极速背单词 Web · 原版 {APP_VERSION}</p>
      </div>
    </AppShell>
  );
}
