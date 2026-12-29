import type { ComponentPropsWithoutRef } from "react";

interface InputProps extends ComponentPropsWithoutRef<"input">{
    id: string;
    label: string;
    error?: string;
}

export function Input({
    id,
    label,
    error,
    className = "",
    ...props
}: InputProps) {
    return (
        <div className="flex flex-col gap-1">
            <label htmlFor={id} className="text-sm font-medium">
                {label}
            </label>
            <input
            {...props}
            id={id}
            aria-invalid={!!error}
            aria-describedby={error ? `${id}-error`: undefined}
            className={`w-full rounded-lg border-white px-3 py-2 text-slate-900 outline-none focus:ring-blue-500 ${error ? "border-red-500" : "border-slate-300"} ${className}`}
            />

            {error && (
                <span id={`${id}-error`} className="text-sm text-red-600">
                    {error}
                </span>
            )}
        </div>
    )
}