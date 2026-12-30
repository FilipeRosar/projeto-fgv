"use client";

import { useState, type FormEvent } from "react";
import { useRouter } from "next/navigation";
import { Modal } from "@/components/ui/Modal";
import { Input } from "@/components/ui/Input";
import { Button } from "@/components/ui/Button";
import { useClientes } from "@/hooks/useClientes";
import { clienteService } from "@/services/cliente.service";
import { maskCnpj, formatCnpj } from "@/utils/formatters";
import type { ClienteResponse } from "@/types/cliente";

interface NovoPedidoModalProps {
    onClose: () => void;
}
export function NovoPedidoModal({ onClose }: NovoPedidoModalProps ){
    const router = useRouter();

    const [cnpj, setCnpj] = useState("");
    const [cliente, setCliete] = useState<ClienteResponse | null>(null);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState("");
    const {
        clientes,
        loading: carregandoClientes,
        error: erroClientes,
    } = useClientes();

    async function buscarCliente(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();

        const digits = cnpj.replace(/\D/g, "");

        if (digits.length !== 14) {
            setError("Informe um CNPJ válido.");
            return;
        }
        setLoading(true);
        setError("");
        setCliete(null);

        try{
            const response = await clienteService.getByCnpj(digits);
            setCliete(response);
        } catch (err) {
            setError(
                err instanceof Error ? err.message : "Erro ao buscar cliente"
            );
        } finally {
            setLoading(false);
        }
    }
    function continuar(){
        if (!cliente) return;

        onClose();
        router.push(`/pedidos/novo?codCliente=${cliente.codCliente}`);
    }
    function selecionarCliente(codigo: string){
        const selecionado = clientes.find(
            (cliente) => cliente.codCliente === Number(codigo)
        );
        setCliete(selecionado ?? null);
        setCnpj(selecionado ? formatCnpj(selecionado.cnpj) : "");
        setError("");
    }
    return (
        <Modal open={true} title="Novo Pedido" onClose={onClose}>
            <form onSubmit={buscarCliente} className="space-y-4">
                <select
                id="selecionarCliente"
                value={cliente?.codCliente ?? ""}
                disabled={carregandoClientes || loading}
                onChange={(e) => selecionarCliente(e.target.value)}
                className="w-full rounded-lg border border-slate-300 bg-white px-3 py-2"
                >
                    <option value="">Selecione um cliente</option>

                    {clientes.map((item) => (
                        <option key={item.codCliente} value={item.codCliente}>
                            {item.nome} - {formatCnpj(item.cnpj)}
                        </option>
                    ))}
                </select>
                
                <Input
                id="cnpj"
                label="CNPJ do Cliente"
                placeholder="00.000.000/0000-00"
                inputMode="numeric"
                value={cnpj}
                disabled={loading}
                error={error || undefined}
                onChange={(e) => {
                    setCnpj(maskCnpj(e.target.value));
                    setCliete(null);
                    setError("");
                }}
                />
                <Button type="submit" disabled={loading}>
                    {loading ? "Buscando..." : "Buscar cliente"}
                </Button>

                {cliente && (
                    <div className="space-y-1 rounded-lg border border-green-200 bg-green-50 p-4">
                        <p className="font-semibold">{cliente.nome}</p>
                        <p className="font-semibold">{formatCnpj(cliente.cnpj)}</p>
                        <p className="font-semibold">{cliente.email}</p>
                    </div>
                )}
                <div className="flex justify-end gap-2">
                    <Button variant="secondary" onClick={onClose}>
                        Cancelar
                    </Button>

                    <Button disabled={!cliente || loading} onClick={continuar}>
                        Continuar
                    </Button>
                    {erroClientes && (
                    <p className="text-sm text-red-600">{erroClientes}</p>
                    )}
                </div>
            </form>
        </Modal>
    );
}