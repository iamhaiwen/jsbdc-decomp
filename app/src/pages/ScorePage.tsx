import { useEffect } from 'react';
import { Navigate } from 'react-router-dom';
import { AppShell } from '../components/AppShell';
import { PageHeader } from '../components/PageHeader';
import { dateKey } from '../lib/date';
import { useGoBack } from '../hooks/useGoBack';
import { useEngine } from '../store/engine';

export function ScorePage() {
  const goBack = useGoBack();
  const currentBook = useEngine((state) => state.currentBook);
  const scores = useEngine((state) => state.scores);
  const currentScore = useEngine((state) => state.currentScore);
  const todayScore = useEngine((state) => state.todayScore);
  const completedRatio = useEngine((state) => state.completedRatio);
  const refreshScores = useEngine((state) => state.refreshScores);

  useEffect(() => {
    void refreshScores();
  }, [refreshScores]);

  if (!currentBook) return <Navigate to="/select-book" replace />;

  const today = dateKey();

  return (
    <AppShell>
      <PageHeader
        title="学习成绩"
        subtitle={currentBook.name}
        back
        onBack={goBack}
      />
      <div className="page">
        <section className="score-hero">
          <p className="score-hero__label">当前成绩</p>
          <p className="score-hero__value">{currentScore.toFixed(1)}</p>
          <p className="score-hero__meta">
            {currentBook.name} · 共 {currentBook.count.toLocaleString('zh-CN')} 词
          </p>
        </section>

        <div className="score-grid">
          <div className="score-card">
            <span className="score-card__label">今日得分</span>
            <span className="score-card__value">{todayScore.toFixed(1)}</span>
          </div>
          <div className="score-card">
            <span className="score-card__label">目前成绩</span>
            <span className="score-card__value">{currentScore.toFixed(1)}</span>
          </div>
          <div className="score-card">
            <span className="score-card__label">完成度</span>
            <span className="score-card__value">{completedRatio.toFixed(1)}%</span>
          </div>
        </div>

        <section className="score-history">
          <h2 className="section-title">历史成绩</h2>
          <div className="score-history__head">
            <span>日期</span>
            <span>得分</span>
          </div>
          {scores.length === 0 ? (
            <p className="muted-text">暂无成绩记录</p>
          ) : (
            <div className="score-history__list">
              {scores.map((record) => (
                <div
                  className={`score-history__row ${record.date === today ? 'is-today' : ''}`}
                  key={record.id}
                >
                  <span>{record.date}</span>
                  <span>{record.score.toFixed(3)}</span>
                </div>
              ))}
            </div>
          )}
        </section>
      </div>
    </AppShell>
  );
}
