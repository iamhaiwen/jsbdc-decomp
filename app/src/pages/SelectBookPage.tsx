import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { AppShell } from '../components/AppShell';
import { PageHeader } from '../components/PageHeader';
import { useGoBack } from '../hooks/useGoBack';
import { useEngine } from '../store/engine';
import { confirmDialog, showToast } from '../store/ui';
import type { BookDetail } from '../types';

const formatCount = (value: number) => value.toLocaleString('zh-CN');

export function SelectBookPage() {
  const navigate = useNavigate();
  const goBack = useGoBack();
  const currentBook = useEngine((state) => state.currentBook);
  const revision = useEngine((state) => state.revision);
  const loadBookDetails = useEngine((state) => state.loadBookDetails);
  const selectBook = useEngine((state) => state.selectBook);

  const [details, setDetails] = useState<BookDetail[] | null>(null);
  const [loading, setLoading] = useState(true);
  const [selecting, setSelecting] = useState(false);

  useEffect(() => {
    let active = true;
    setLoading(true);
    loadBookDetails()
      .then((data) => {
        if (!active) return;
        setDetails(data);
        setLoading(false);
      })
      .catch(() => {
        if (!active) return;
        setLoading(false);
        showToast('词库加载失败，请稍后重试', 'error');
      });
    return () => {
      active = false;
    };
  }, [loadBookDetails, revision]);

  const handleSelect = async (book: BookDetail) => {
    if (book.isCurrent || selecting) return;
    const confirmed = await confirmDialog({
      title: '选择课本',
      message: `您选择了 ${book.name}，是否进行学习？`,
      confirmText: '开始学习',
    });
    if (!confirmed) return;

    setSelecting(true);
    try {
      await selectBook(book.id);
      navigate('/review', { replace: true });
    } catch {
      showToast('切换词库失败，请稍后重试', 'error');
    } finally {
      setSelecting(false);
    }
  };

  return (
    <AppShell>
      <PageHeader
        title="选择词库"
        subtitle="选择一本词书开始学习"
        back={Boolean(currentBook)}
        onBack={goBack}
      />
      <div className="page">
        {loading && !details ? (
          <div className="book-list">
            {Array.from({ length: 6 }, (_, index) => (
              <div className="book-card book-card--skeleton" key={index}>
                <span className="skeleton skeleton--avatar" />
                <div className="book-card__body">
                  <span className="skeleton skeleton--medium" />
                  <span className="skeleton skeleton--short" />
                </div>
              </div>
            ))}
          </div>
        ) : (
          <div className="book-list">
            {details?.map((book) => (
              <button
                key={book.id}
                type="button"
                className={`book-card ${book.isCurrent ? 'is-current' : ''}`}
                aria-current={book.isCurrent ? 'true' : undefined}
                disabled={selecting || book.isCurrent}
                onClick={() => void handleSelect(book)}
              >
                <img
                  className="book-card__icon"
                  src={book.isCurrent ? '/assets/voice-check.png' : '/assets/book-library.png'}
                  alt=""
                  draggable={false}
                />
                <span className="book-card__body">
                  <span className="book-card__title-row">
                    <span className="book-card__title">{book.name}</span>
                    {book.isCurrent && <span className="badge">当前</span>}
                  </span>
                  <span className="book-card__meta">
                    共 {formatCount(book.count)} · 在学 {formatCount(book.learningCount)} · 已会{' '}
                    {formatCount(book.learnedCount)}
                  </span>
                </span>
              </button>
            ))}
          </div>
        )}

        {selecting && (
          <div className="inline-loading" role="status">
            <span className="loading-spinner loading-spinner--small" />
            正在切换词库...
          </div>
        )}
      </div>
    </AppShell>
  );
}
