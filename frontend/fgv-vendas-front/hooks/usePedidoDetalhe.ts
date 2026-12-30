import { useEffect, useState } from "react";
import { pedidoService } from "@/services/pedido.service";
import type { PedidoDetalheResponse } from "@/types/pedidos";

export function usePedidoDetalhe(codPedido: number) {
    const [pedido, setPedido] = useState<PedidoDetalheResponse | null>(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        let active = true;

        async function carregarPedido() {
            try{
                const response = await pedidoService.getById(codPedido);

                if (active) setPedido(response);
            } catch (err){
                if (active){
                    setError (err instanceof Error ? err.message : "Erro ao buscar pedido.");
                }
            } finally {
                if (active) setLoading(false);
            }
        }
        void carregarPedido();

        return () => {
            active = false;
        };
    }, [codPedido]);
    return { pedido, loading, error }
}