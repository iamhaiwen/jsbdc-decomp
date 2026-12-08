import { useEffect, useState } from 'react';
import { getDictEntry } from '../lib/data';
import type { DictEntry } from '../types';

interface DictState {
  entry: DictEntry | null;
  loading: boolean;
  failed: boolean;
}

export const useDictEntry = (english: string | null): DictState => {
  const [state, setState] = useState<DictState>({
    entry: null,
    loading: false,
    failed: false,
  });

  useEffect(() => {
    if (!english) {
      setState({ entry: null, loading: false, failed: false });
      return;
    }

    let cancelled = false;
    setState({ entry: null, loading: true, failed: false });

    getDictEntry(english)
      .then((entry) => {
        if (!cancelled) setState({ entry, loading: false, failed: false });
      })
      .catch(() => {
        if (!cancelled) setState({ entry: null, loading: false, failed: true });
      });

    return () => {
      cancelled = true;
    };
  }, [english]);

  return state;
};
