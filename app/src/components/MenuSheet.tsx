import { Info, Mail, Settings, Star, Volume2 } from 'lucide-react';
import { useNavigate } from 'react-router-dom';
import { APP_TITLE, APP_VERSION, FEEDBACK_EMAIL } from '../config';
import { showToast } from '../store/ui';
import { BottomSheet } from './BottomSheet';

interface MenuSheetProps {
  open: boolean;
  onClose: () => void;
}

export function MenuSheet({ open, onClose }: MenuSheetProps) {
  const navigate = useNavigate();

  const go = (path: string) => {
    onClose();
    navigate(path);
  };

  const feedback = () => {
    onClose();
    const subject = encodeURIComponent(`${APP_TITLE} Web ${APP_VERSION} 反馈`);
    window.location.href = `mailto:${FEEDBACK_EMAIL}?subject=${subject}`;
  };

  const rate = () => {
    onClose();
    showToast('感谢支持！', 'success');
  };

  return (
    <BottomSheet open={open} title="更多" onClose={onClose}>
      <div className="menu-list">
        <button type="button" className="menu-item" onClick={() => go('/voice')}>
          <Volume2 size={22} />
          <span>发音设置</span>
        </button>
        <button type="button" className="menu-item" onClick={() => go('/option')}>
          <Settings size={22} />
          <span>设置</span>
        </button>
        <button type="button" className="menu-item" onClick={feedback}>
          <Mail size={22} />
          <span>反馈意见</span>
        </button>
        <button type="button" className="menu-item" onClick={rate}>
          <Star size={22} />
          <span>给个好评</span>
        </button>
        <button type="button" className="menu-item" onClick={() => go('/about')}>
          <Info size={22} />
          <span>关于</span>
        </button>
      </div>
    </BottomSheet>
  );
}
