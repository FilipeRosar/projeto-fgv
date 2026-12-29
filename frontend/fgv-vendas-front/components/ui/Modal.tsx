"use client";

import { on } from "events";
import { useEffect, useId, useRef } from "react";
import type { ReactNode } from "react";


interface ModalProps {
    open: boolean;
    title: string;
    onClose: () => void;
    children: ReactNode;
}
export function Modal({
    open,
    title,
    onClose,
    children,
    }: ModalProps) {
        const dialogRef = useRef<HTMLDialogElement>(null);
        const titleId = useId();

        useEffect(() => {
            const dialog = dialogRef.current;

            if (!dialog) return;

            if (open && !dialog.open){
                dialog.showModal();
            } else if (!open && dialog.open){
                dialog.close();
            }
        }, [open]);
        return (
            <dialog
            ref={dialogRef}
            aria-labelledby={titleId}
            onCancel={(event) => {
                event.preventDefault();
                onClose();
            }}
            className="m-auto max-h-[90vh] max-w-lg overflow-y-auto rounded-xl bg-white p-6 text-slate-900 shadow-x1 backdrop:bg-black/50"
            >
                <div className="mb-4 flex items-center justify-between">
                    <h2 id={titleId} className="text-x1 font-semibold">
                        {title}
                    </h2>
                    <button type="button" onClick={onClose} aria-label="Fechar">
                        X
                    </button>
                </div>
                {children}
            </dialog>
        );
    }