import { useEffect, useState } from "react";
import { pedidoService } from "@/services/pedido.service";
import type { PedidoResumoResponse,
    PedidoFiltros
 } from "@/types/pedidos";

export function usePedidos(){
    const [pedidos, setPedidos] = useState<PedidoResumoResponse[]>([]);
    const [filtros, setFiltros] = useState<PedidoFiltros>({});
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    function aplicarFiltros(novosFiltros: PedidoFiltros){
        setLoading(true);
        setError(null);
        setFiltros({ ...novosFiltros });
    }

    useEffect(() => {
        let active = true;

        async function carregarPedidos() {
            try{
                const response = await pedidoService.getAll(filtros);

                if (active){
                    setPedidos(response);
                }
            } catch (err) {
                if (active){
                    setError(
                        err instanceof Error ? err.message: "Erro ao buscar pedidos."
                    );
                }
            } finally {
                if (active){
                    setLoading(false);
                }
            }
        }
        void carregarPedidos();

        return () => {
            active = false;
        };
    }, [filtros]);
    return { pedidos, loading, error, aplicarFiltros }
}