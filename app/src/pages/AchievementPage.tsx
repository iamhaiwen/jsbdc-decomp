import { useRef, useState } from 'react';
import { AppShell } from '../components/AppShell';
import { PageHeader } from '../components/PageHeader';
import { useGoBack } from '../hooks/useGoBack';
import { useEngine } from '../store/engine';
import type { UserWordRecord } from '../types';

const TABS = ['待复习单词', '学会的单词', '在学的单词'];

function WordList({ words }: { words: UserWordRecord[] }) {
  return (
    <div className="word-list">
      <div className="word-list__head">
        <span>共 {words.length} 个</span>
        <span>记忆级别</span>
      </div>
      {words.length === 0 ? (
        <p className="muted-text">暂无单词</p>
      ) : (
        <div className="word-list__rows">
          {words.map((word) => (
            <div className="word-list__row" key={word.english}>
              <span className="word-list__english">{word.english}</span>
              <span className="word-list__level">{word.rememberLevel}</span>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}

export function AchievementPage() {
  const goBack = useGoBack();
  const currentBook = useEngine((state) => state.currentBook);
  const revision = useEngine((state) => state.revision);
  const getReviewWords = useEngine((state) => state.getReviewWords);
  const getAchievementWords = useEngine((state) => state.getAchievementWords);
  const getLearningWords = useEngine((state) => state.getLearningWords);

  const [active, setActive] = useState(0);
  const scrollRef = useRef<HTMLDivElement>(null);

  void revision;
  const reviewWords = getReviewWords();
  const achievementWords = getAchievementWords();
  const learningWords = getLearningWords();

  const goToTab = (index: number) => {
    setActive(index);
    const container = scrollRef.current;
    if (!container) return;
    container.scrollTo({
      left: index * container.clientWidth,
      behavior: 'smooth',
    });
  };

  const handleScroll = () => {
    const container = scrollRef.current;
    if (!container || container.clientWidth === 0) return;
    const index = Math.max(
      0,
      Math.min(TABS.length - 1, Math.round(container.scrollLeft / container.clientWidth)),
    );
    if (index !== active) setActive(index);
  };

  return (
    <AppShell>
      <PageHeader
        title="学习成果"
        subtitle={currentBook?.name}
        back
        onBack={goBack}
      />
      <div className="page page--flush">
        <div className="panorama-tabs" role="tablist" aria-label="学习成果分类">
          {TABS.map((tab, index) => (
            <button
              key={tab}
              type="button"
              role="tab"
              aria-selected={active === index}
              className={`panorama-tab ${active === index ? 'is-active' : ''}`}
              onClick={() => goToTab(index)}
            >
              {tab}
            </button>
          ))}
        </div>

        <div
          className="panorama"
          ref={scrollRef}
          onScroll={handleScroll}
          role="tabpanel"
          aria-label={TABS[active]}
        >
          <div className="panorama__panel">
            <WordList words={reviewWords} />
          </div>
          <div className="panorama__panel">
            <WordList words={achievementWords} />
          </div>
          <div className="panorama__panel">
            <WordList words={learningWords} />
          </div>
        </div>
      </div>
    </AppShell>
  );
}
