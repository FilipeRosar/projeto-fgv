import { useEffect, useState } from "react";
import { clienteService } from "@/services/cliente.service";
import type { ClienteResponse } from "@/types/cliente";

export function useClientes(){
    const [clientes, setCliente] = useState<ClienteResponse[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        let active = true;

        async function carregarClientes() {
            try {
                const response = await clienteService.getAll();

                if (active) setCliente(response);
            } catch (err){
                if (active){
                    setError(err instanceof Error ? err.message : "Erro ao buscar cliente");
                }
            }
            finally {
                if (active) setLoading(false);
            }
        }
        void carregarClientes();

        return () => {
            active = false
        };
    }, []);
    return { clientes, loading, error }
}