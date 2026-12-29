import { api } from "@/lib/api";
import type { ClienteResponse, CreateClienteRequest } from "@/types/cliente";

export const clienteService = {
    async getAll(){
        const response = await api.get<ClienteResponse[]>("/clientes");
        return response.data;
    },
    async getById(codCliente: number){
        const response = await api.get<ClienteResponse>(
            `/clientes/${codCliente}`
        );
        return response.data;
    },
    async getByCnpj(cnpj: string){
        const response = await api.get<ClienteResponse>(
            "/clientes/cnpj",
            { params: { cnpj } }
        );
        return response.data;
    },
    async create(request: CreateClienteRequest){
        const response = await api.post<ClienteResponse>(
            "/clientes",
            request
        );
        return response.data;
    }
};