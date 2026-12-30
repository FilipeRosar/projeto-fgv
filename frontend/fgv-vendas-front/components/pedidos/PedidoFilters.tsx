"use client";

import { useState, type FormEvent } from "react";
import { Button } from "@/components/ui/Button";
import { Input } from "@/components/ui/Input";
import { useClientes } from "@/hooks/useClientes";
import type { PedidoFiltros } from "@/types/pedidos";

interface PedidoFiltersProps {
    onFiltrar: (filtros: PedidoFiltros) => void;
}

export function PedidoFilters({ onFiltrar } : PedidoFiltersProps){
    const { clientes, loading, error } = useClientes();

    const [codCliente, setCodCliente] = useState("");
    const [dataInicio, setDataInicio] = useState("");
    const [dataFim, setDataFim] = useState("");

    function handleSubmit(event: FormEvent<HTMLFormElement>){
        event.preventDefault();

        onFiltrar({
            codCliente: codCliente ? Number(codCliente) : undefined,
            dataInicio: dataInicio || undefined,
            dataFim: dataFim || undefined,
        });
    }
    function handleLimpar(){
        setCodCliente("");
        setDataInicio("");
        setDataFim("");
        onFiltrar({});
    }
    return (
        <form
        onSubmit={handleSubmit}
        className="grid gap-4 rounded-xl border border-slate-200 bg-white p-5 md:grid-cols-2 xl:grid-cols-4"
        >
            <div className="flex flex-col gap-1">
                <label htmlFor="cliente" className="text-sm font-medium">
                    Cliente
                </label>
                <select
                id="cliente"
                value={codCliente}
                disabled={loading || !!error}
                onChange={(e) => setCodCliente(e.target.value)}
                className="rounded-lg border border-slate-300 bg-white px-3 py-2"
                >
                    <option value="">Todos os Clientes</option>
                    {clientes.map((clientes) => (
                        <option key={clientes.codCliente} value={clientes.codCliente}>
                            {clientes.nome}
                        </option>
                    ))}
                </select>
                {error && <span role="alert" className="text-sm text-red-600">{error}</span>}
            </div>
            <Input
            id="dataInicio"
            label="Data Inicial"
            type="date"
            value={dataInicio}
            max={dataFim || undefined}
            onChange={(e) => setDataInicio(e.target.value)}/>

            <Input
            id="dataFim"
            label="Data Final"
            type="date"
            value={dataFim}
            min={dataInicio || undefined}
            onChange={(e) => setDataFim(e.target.value)}
            />
            <div className="flex items-end gap-2">
                <Button type="submit">Filtrar</Button>
                <Button variant="secondary" onClick={handleLimpar}>
                    Limpar
                </Button>
            </div>
        </form>
    );
}