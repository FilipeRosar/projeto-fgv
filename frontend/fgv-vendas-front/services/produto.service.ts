import { api } from "@/lib/api";
import type {
    ProdutoResponse,
    CreateProdutoRequest
} from "@/types/produto";

export const produtoService = {
    async getAll(){
        const response = await api.get<ProdutoResponse[]>("/produtos");
        return response.data;
    },
    async getById(codProduto: number){
        const response = await api.get<ProdutoResponse>(
            `/produtos/${codProduto}`
        );
        return response.data;
    },
    async create(request: CreateProdutoRequest){
        const response = await api.post<ProdutoResponse>(
            "/produtos",
            request
        );
        return response.data;
    }
}