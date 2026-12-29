"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";

const links = [
    { href: "/", label: "Produtos" },
    { href: "/produtos/cadastro", label: "Produtos" },
    { href: "/clientes/cadastro", label: "Clientes" },
];
export function Header(){
    const pathname = usePathname();
    return(
        <header className="border-b border-slate-200 bg-white">
            <div className="mx-auto flex max-w-7x1 flex-wrap items-center justify-between gap-4 px-6 py-4">
                <Link href="/" className="text-xl font-bold text-slate-900">
                    FGV<span className="text-blue-600">Vendas</span>
                </Link>
                <nav className="flex flex-wrap gap-2" aria-label="Menu principal">
                    {links.map((link) => {
                        const active =
                        pathname === link.href ||
                        (link.href === "/" && pathname.startsWith("/pedidos/"));
                        return (
                            <Link
                                key={link.href}
                                href={link.href}
                                aria-current={pathname === link.href ? "page" : undefined}
                                className={`rounded-lg px-4 py-2 text-sm font-medium transition-colors ${active
                                    ? "bg-blue-50 text-blue-700"
                                    : "text-slate-600 hover:bg-slate-100"
                                }`}
                                >
                                    {link.label}
                                </Link>
                        );
                    })}
                </nav>
            </div>
        </header>
    )
}