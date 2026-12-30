import { useEffect, useState } from "react";
import { clienteService } from "@/services/cliente.service";
import { produtoService } from "@/services/produto.service";
import type { ClienteResponse } from "@/types/cliente";
import type { ProdutoResponse } from "@/types/produto";

export function useDadosNovoPedido(codCliente: number){
    const [cliente, setCliente] = useState<ClienteResponse | null>(null);
    const [produtos, setProdutos] = useState<ProdutoResponse[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        let active = true;
        async function carregarDados() {
            try{
                const [clienteResponse, produtosResponse] = await Promise.all([
                    clienteService.getById(codCliente),
                    produtoService.getAll(),
                ]);
                if (active) {
                    setCliente(clienteResponse);
                    setProdutos(produtosResponse);
                }
            } catch (err) {
                if (active) {
                    setError(
                        err instanceof Error ? err.message : "Erro ao carregar dados."
                    );
                }
            } finally {
                if (active) setLoading(false);
            }
    }
    void carregarDados();
    return () => {
        active = false;
    };
}, [codCliente]);
    return { cliente, produtos, loading, error }
}
