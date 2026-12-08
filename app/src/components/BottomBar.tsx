import { MoreHorizontal } from 'lucide-react';

interface BottomBarProps {
  disabled?: boolean;
  onAddKnown: () => void;
  onAchievement: () => void;
  onScore: () => void;
  onBooks: () => void;
  onMenu: () => void;
}

export function BottomBar({
  disabled,
  onAddKnown,
  onAchievement,
  onScore,
  onBooks,
  onMenu,
}: BottomBarProps) {
  return (
    <nav className="bottom-bar" aria-label="主要操作">
      <button
        type="button"
        className="bottom-bar__item"
        onClick={onAddKnown}
        disabled={disabled}
      >
        <img src="/assets/app-remove.png" alt="" className="bottom-bar__icon" />
        <span>加为熟词</span>
      </button>
      <button type="button" className="bottom-bar__item" onClick={onAchievement}>
        <img src="/assets/achievement.png" alt="" className="bottom-bar__icon" />
        <span>学习成果</span>
      </button>
      <button type="button" className="bottom-bar__item" onClick={onScore}>
        <img src="/assets/score.png" alt="" className="bottom-bar__icon" />
        <span>成绩</span>
      </button>
      <button type="button" className="bottom-bar__item" onClick={onBooks}>
        <img src="/assets/selectbook.png" alt="" className="bottom-bar__icon" />
        <span>词库</span>
      </button>
      <button type="button" className="bottom-bar__item" onClick={onMenu}>
        <MoreHorizontal size={26} className="bottom-bar__svg" />
        <span>更多</span>
      </button>
    </nav>
  );
}
