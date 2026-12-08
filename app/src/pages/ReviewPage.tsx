import { useEffect, useRef, useState } from 'react';
import { Navigate, useNavigate } from 'react-router-dom';
import { AppShell } from '../components/AppShell';
import { BottomBar } from '../components/BottomBar';
import { EmptyState } from '../components/EmptyState';
import { MenuSheet } from '../components/MenuSheet';
import { WordDetails } from '../components/WordDetails';
import { ACHIEVEMENT_LEVEL, NEW_WORD_REMEMBER_TIMES } from '../config';
import { useDictEntry } from '../hooks/useDictEntry';
import { pronunciation } from '../lib/pronunciation';
import { useEngine } from '../store/engine';
import { useSettings } from '../store/settings';
import { confirmDialog, showToast } from '../store/ui';

type ReviewMode = 'ask' | 'next' | 'judge';

export function ReviewPage() {
  const navigate = useNavigate();
  const currentBook = useEngine((state) => state.currentBook);
  const currentWord = useEngine((state) => state.currentWord);
  const words = useEngine((state) => state.words);
  const queueLength = useEngine((state) => state.queue.length);
  const busy = useEngine((state) => state.busy);
  const rememberWord = useEngine((state) => state.rememberWord);
  const forgetWord = useEngine((state) => state.forgetWord);
  const completeRememberWord = useEngine((state) => state.completeRememberWord);

  const autoPlayVoice = useSettings((state) => state.autoPlayVoice);
  const pronunciationType = useSettings((state) => state.pronunciationType);
  const showSynonym = useSettings((state) => state.showSynonym);
  const showWordGroup = useSettings((state) => state.showWordGroup);
  const showSentence = useSettings((state) => state.showSentence);

  const [mode, setMode] = useState<ReviewMode>('ask');
  const [menuOpen, setMenuOpen] = useState(false);
  const scrollRef = useRef<HTMLDivElement>(null);
  const lastAutoPlayed = useRef<string | null>(null);

  const record = currentWord ? words[currentWord] : undefined;
  const { entry, loading } = useDictEntry(currentWord);

  useEffect(() => {
    setMode('ask');
    scrollRef.current?.scrollTo({ top: 0, behavior: 'auto' });
  }, [currentWord]);

  useEffect(() => {
    if (!currentWord || !autoPlayVoice || lastAutoPlayed.current === currentWord) return;
    lastAutoPlayed.current = currentWord;
    const timer = window.setTimeout(() => {
      pronunciation.play(currentWord, pronunciationType, { silent: true });
    }, 180);
    return () => window.clearTimeout(timer);
  }, [currentWord, autoPlayVoice, pronunciationType]);

  useEffect(() => () => pronunciation.stop(), []);

  if (!currentBook) return <Navigate to="/select-book" replace />;

  const playVoice = () => {
    if (!record) return;
    pronunciation.play(record.english, pronunciationType);
  };

  const handleAddKnown = async () => {
    if (!record) {
      showToast('目前没有需要记忆的单词');
      return;
    }
    const confirmed = await confirmDialog({
      title: '加为熟词',
      message:
        '当前单词加为熟词后，将不再出现在你的复习和学习计划中，是否继续？',
      confirmText: '加为熟词',
    });
    if (!confirmed) return;
    setMode('ask');
    await completeRememberWord();
    showToast('已加为熟词', 'success');
  };

  const handleDontKnow = () => setMode('next');
  const handleKnow = () => setMode('judge');

  const handleNext = async () => {
    setMode('ask');
    await forgetWord();
  };

  const handleWrong = async () => {
    setMode('ask');
    await forgetWord();
  };

  const handleRight = async () => {
    setMode('ask');
    await rememberWord();
  };

  const status = record
    ? record.isInTheWordBook
      ? record.rememberLevel === ACHIEVEMENT_LEVEL
        ? '熟词'
        : '学习中'
      : '生词'
    : '';

  const levelText = record
    ? record.isInTheWordBook
      ? `${record.rememberLevel + 1} / ${ACHIEVEMENT_LEVEL + 1}`
      : `${record.rememberTimes + 1} / ${NEW_WORD_REMEMBER_TIMES}`
    : '';

  return (
    <AppShell
      footer={
        <BottomBar
          disabled={!record || busy}
          onAddKnown={() => void handleAddKnown()}
          onAchievement={() => navigate('/achievement')}
          onScore={() => navigate('/score')}
          onBooks={() => navigate('/select-book')}
          onMenu={() => setMenuOpen(true)}
        />
      }
    >
      <div className="review-page">
        <header className="review-header">
          <div>
            <p className="review-header__book">{currentBook.name}</p>
            {record && (
              <div className="review-header__meta">
                <span className={`pill ${status === '熟词' ? 'pill--success' : ''}`}>
                  {status}
                </span>
                <span className="review-header__level">{levelText}</span>
              </div>
            )}
          </div>
          <span className="review-header__queue">{queueLength} 个待学</span>
        </header>

        {record ? (
          <>
            <div className="review-scroll" ref={scrollRef}>
              <div className="review-scroll__inner">
                <div className="word-row">
                  <h1 className="review-word">{record.english}</h1>
                  <button
                    type="button"
                    className="speaker-button"
                    onClick={playVoice}
                    aria-label="播放发音"
                    disabled={!pronunciation.supported}
                  >
                    <img
                      src={
                        pronunciation.supported
                          ? '/assets/voice-yes.png'
                          : '/assets/voice-no.png'
                      }
                      alt=""
                      draggable={false}
                    />
                  </button>
                </div>

                {mode === 'ask' ? (
                  <div className="review-prompt">
                    <p className="review-prompt__title">这个单词认识吗？</p>
                    <p className="review-prompt__hint">
                      先回忆意思，再选择“认识”或“不认识”。
                    </p>
                  </div>
                ) : (
                  <WordDetails
                    entry={entry}
                    loading={loading}
                    showSynonym={showSynonym}
                    showWordGroup={showWordGroup}
                    showSentence={showSentence}
                  />
                )}
              </div>
            </div>

            <div className="review-actions">
              {mode === 'ask' && (
                <>
                  <button
                    type="button"
                    className="review-choice"
                    onClick={handleDontKnow}
                    disabled={busy}
                  >
                    <img src="/assets/nav-no.png" alt="" draggable={false} />
                    <span>不认识</span>
                  </button>
                  <button
                    type="button"
                    className="review-choice review-choice--accent"
                    onClick={handleKnow}
                    disabled={busy}
                  >
                    <img src="/assets/nav-yes.png" alt="" draggable={false} />
                    <span>认识</span>
                  </button>
                </>
              )}

              {mode === 'next' && (
                <button
                  type="button"
                  className="review-choice review-choice--wide"
                  onClick={() => void handleNext()}
                  disabled={busy}
                >
                  <img src="/assets/nav-next.png" alt="" draggable={false} />
                  <span>下一个</span>
                </button>
              )}

              {mode === 'judge' && (
                <>
                  <button
                    type="button"
                    className="review-choice"
                    onClick={() => void handleWrong()}
                    disabled={busy}
                  >
                    <img src="/assets/nav-incorrect.png" alt="" draggable={false} />
                    <span>错误</span>
                  </button>
                  <button
                    type="button"
                    className="review-choice review-choice--accent"
                    onClick={() => void handleRight()}
                    disabled={busy}
                  >
                    <img src="/assets/nav-right.png" alt="" draggable={false} />
                    <span>正确</span>
                  </button>
                </>
              )}
            </div>
          </>
        ) : (
          <div className="review-scroll">
            <EmptyState />
          </div>
        )}
      </div>

      <MenuSheet open={menuOpen} onClose={() => setMenuOpen(false)} />
    </AppShell>
  );
}
