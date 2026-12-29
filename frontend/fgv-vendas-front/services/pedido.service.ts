import { api } from "@/lib/api";
import type {
  CreatePedidoRequest,
  PedidoCreatedResponse,
  PedidoResumoResponse,
  PedidoDetalheResponse,
  PedidoFiltros,
} from "@/types/pedidos";

export const pedidoService = {
    async getAll(filtros: PedidoFiltros = {}){
        const response = await api.get<PedidoResumoResponse[]>(
            "/pedidos",
            { params: filtros }
        );
        return response.data;
    },
    async getById(codPedido: number){
        const response = await api.get<PedidoDetalheResponse>(
            `/pedidos/${codPedido}`
        );
        return response.data;
    },
    async create(request: CreatePedidoRequest){
        const response = await api.post<PedidoCreatedResponse>(
            "/pedidos",
            request
        );
        return response.data;
    }
}
