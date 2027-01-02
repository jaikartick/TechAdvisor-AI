
import { useState } from 'react';
import type { FormEvent } from 'react';
import { Sparkles } from 'lucide-react';
import { ErrorNotice, Loading } from '../../shared/feedback';
import { useAssistant } from './useAssistant';

const MAX_QUESTION_LENGTH = 2000;

export default function AssistantPage() {
    const [question, setQuestion] = useState('');

    const { answer, error, isLoading, ask, cancel } = useAssistant();

    const canSubmit = question.trim().length > 0 && question.length <= MAX_QUESTION_LENGTH && !isLoading;

    function handleSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();

        if (canSubmit) {
            void ask(question);
        }
    }

    return (
        <>
        <header className="page-heading">
            <h1>AI Assistant</h1>
            <p className="muted">
            Ask questions about computers, hardware,
            storage, processors and technology.
            </p>
        </header>

        <section className="panel">
            <form className="stack" onSubmit={handleSubmit}>
            <label>
                Your question

                <textarea
                value={question}
                onChange={(event) =>
                    setQuestion(event.target.value)
                }
                placeholder="What is the difference between SATA and NVMe SSDs?"
                maxLength={MAX_QUESTION_LENGTH}
                disabled={isLoading}
                rows={5}
                required
                style={{
                    width: '100%',
                    boxSizing: 'border-box',
                    padding: 12,
                    resize: 'vertical',
                    font: 'inherit',
                }}
                />
            </label>

            <p className="muted small-text">
                {question.length} / {MAX_QUESTION_LENGTH}
            </p>

            <button
                type="submit"
                className="button primary"
                disabled={!canSubmit}
            >
                <Sparkles size={18} aria-hidden />
                {isLoading ? 'Generating…' : 'Ask Assistant'}
            </button>

            {isLoading && (
                <button
                type="button"
                className="button secondary"
                onClick={cancel}
                >
                Cancel
                </button>
            )}
            </form>
        </section>

        {isLoading && (
            <Loading label="AI is generating your answer…" />
        )}

        {error && <ErrorNotice error={error} />}

        {answer && (
            <section
            className="panel"
            aria-live="polite"
            style={{ marginTop: 20 }}
            >
            <h2>AI Response</h2>

            <div
                style={{
                whiteSpace: 'pre-wrap',
                overflowWrap: 'anywhere',
                lineHeight: 1.7,
                }}
            >
                {answer}
            </div>
            </section>
        )}

        <p className="muted small-text">
            AI-generated answers may contain inaccuracies.
            Verify important technical information.
        </p>
        </>
    );
}