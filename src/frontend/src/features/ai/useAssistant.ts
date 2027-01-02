import { useEffect, useRef, useState } from 'react';
import { ApiError } from '../../shared/http';
import { askAssistant } from './api';

function normalizeError(error: unknown): Error {
    const messages: Record<number, string> = {
        502: 'The AI assistant returned an incomplete or invalid answer.',
        503: 'The AI assistant is currently unavailable.',
        504: 'The AI assistant took too long to respond.',
    };

    if (error instanceof ApiError) {
        const message = messages[error.status];
        if (message) {
            return new ApiError(message, error.status, error.kind, error.traceId, error.fieldErrors);
        }

        return error;
    }

    return error instanceof Error ? error : new Error('Unable to get an AI response.');
}

export function useAssistant() {
    const [answer, setAnswer] = useState('');
    const [error, setError] = useState<Error|null>(null);
    const [isLoading, setIsLoading] = useState(false);
    const abortControllerRef = useRef<AbortController|null>(null);

    useEffect(() => {
        return () => {
            const controller = abortControllerRef.current;
            abortControllerRef.current = null;
            controller?.abort();
        };
    }, []);

    async function ask(question: string) :Promise<void> {
        if(abortControllerRef.current) return;

        const controller = new AbortController();
        abortControllerRef.current = controller;

        setAnswer('');
        setError(null);
        setIsLoading(true);

        try{
            const response = await askAssistant({ question }, controller.signal);

            if(abortControllerRef.current !== controller) return;

            setAnswer(response.answer);
        } catch (error:unknown) {
            if(!controller.signal.aborted && abortControllerRef.current === controller) {
                setError(normalizeError(error));
            }
        } finally {
            if (abortControllerRef.current === controller) {
                abortControllerRef.current = null;
                setIsLoading(false);
            }
        }
    }

    function cancel() {
        const controller = abortControllerRef.current;
        abortControllerRef.current = null;

        controller?.abort();
        setIsLoading(false);
    }

    return { answer, error, isLoading, ask, cancel };
}
