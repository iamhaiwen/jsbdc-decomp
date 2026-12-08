import type { ReactNode } from 'react';
import type { DictEntry } from '../types';

interface WordDetailsProps {
  entry: DictEntry | null;
  loading: boolean;
  showSynonym: boolean;
  showWordGroup: boolean;
  showSentence: boolean;
}

function DetailSection({ label, children }: { label: string; children: ReactNode }) {
  return (
    <section className="detail-section">
      <div className="detail-section__label">
        <span className="detail-section__bar" />
        <span>{label}</span>
      </div>
      <div className="detail-section__content">{children}</div>
    </section>
  );
}

function PairList({ pairs }: { pairs: [string, string][] }) {
  return (
    <div className="pair-list">
      {pairs.map(([english, chinese], index) => (
        <div className="pair" key={`${english}-${index}`}>
          <p className="pair__english">{english}</p>
          {chinese && <p className="pair__chinese">{chinese}</p>}
        </div>
      ))}
    </div>
  );
}

function Skeleton() {
  return (
    <div className="detail-skeleton" aria-hidden="true">
      <span className="skeleton skeleton--short" />
      <span className="skeleton" />
      <span className="skeleton skeleton--medium" />
    </div>
  );
}

export function WordDetails({
  entry,
  loading,
  showSynonym,
  showWordGroup,
  showSentence,
}: WordDetailsProps) {
  if (loading) return <Skeleton />;

  if (!entry) {
    return <p className="detail-empty">词典中暂无该词条。</p>;
  }

  const sentence = entry.sents[0];

  return (
    <div className="word-details">
      {entry.sm && (
        <DetailSection label="音标">
          <p className="detail-soundmark">{entry.sm}</p>
        </DetailSection>
      )}

      {entry.c && (
        <DetailSection label="释义">
          <p className="detail-chinese">{entry.c}</p>
        </DetailSection>
      )}

      {showSynonym && entry.syns.length > 0 && (
        <DetailSection label="同义">
          <PairList pairs={entry.syns} />
        </DetailSection>
      )}

      {showWordGroup && entry.wg.length > 0 && (
        <DetailSection label="词组">
          <PairList pairs={entry.wg} />
        </DetailSection>
      )}

      {showSentence && sentence && (
        <DetailSection label="例句">
          <div className="pair">
            <p className="pair__english">{sentence[0]}</p>
            {sentence[1] && <p className="pair__chinese">{sentence[1]}</p>}
          </div>
        </DetailSection>
      )}
    </div>
  );
}
