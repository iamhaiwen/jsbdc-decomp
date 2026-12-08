import { useSyncExternalStore } from 'react';
import { pronunciation } from '../lib/pronunciation';

export const usePronunciationStatus = () =>
  useSyncExternalStore(
    pronunciation.subscribeStatus,
    pronunciation.getStatusSnapshot,
    pronunciation.getStatusSnapshot,
  );
