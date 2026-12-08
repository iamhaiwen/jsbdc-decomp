import { useEffect } from 'react';
import { BrowserRouter, Navigate, Route, Routes, useLocation } from 'react-router-dom';
import { LoadingScreen } from './components/LoadingScreen';
import { AboutPage } from './pages/AboutPage';
import { AchievementPage } from './pages/AchievementPage';
import { OptionPage } from './pages/OptionPage';
import { ReviewPage } from './pages/ReviewPage';
import { ScorePage } from './pages/ScorePage';
import { SelectBookPage } from './pages/SelectBookPage';
import { VoicePage } from './pages/VoicePage';
import { useEngine } from './store/engine';
import { useSettings } from './store/settings';

function ScrollToTop() {
  const { pathname } = useLocation();

  useEffect(() => {
    document.querySelector('.app-main')?.scrollTo({ top: 0, behavior: 'auto' });
  }, [pathname]);

  return null;
}

function HomeRedirect() {
  const userBookId = useSettings((state) => state.userBookId);
  return <Navigate to={userBookId ? '/review' : '/select-book'} replace />;
}

function AppRoutes() {
  const status = useEngine((state) => state.status);

  if (status !== 'ready') return <LoadingScreen />;

  return (
    <>
      <ScrollToTop />
      <Routes>
        <Route path="/" element={<HomeRedirect />} />
        <Route path="/review" element={<ReviewPage />} />
        <Route path="/select-book" element={<SelectBookPage />} />
        <Route path="/score" element={<ScorePage />} />
        <Route path="/achievement" element={<AchievementPage />} />
        <Route path="/voice" element={<VoicePage />} />
        <Route path="/option" element={<OptionPage />} />
        <Route path="/about" element={<AboutPage />} />
        <Route path="*" element={<Navigate to="/" replace />} />
      </Routes>
    </>
  );
}

export default function App() {
  const init = useEngine((state) => state.init);

  useEffect(() => {
    void init();

    const save = () => useEngine.getState().saveQueue();
    const handleVisibility = () => {
      if (document.visibilityState === 'hidden') save();
    };

    window.addEventListener('pagehide', save);
    document.addEventListener('visibilitychange', handleVisibility);

    return () => {
      window.removeEventListener('pagehide', save);
      document.removeEventListener('visibilitychange', handleVisibility);
    };
  }, [init]);

  return (
    <BrowserRouter>
      <AppRoutes />
    </BrowserRouter>
  );
}
