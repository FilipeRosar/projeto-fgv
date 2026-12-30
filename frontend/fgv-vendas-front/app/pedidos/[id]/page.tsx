import { Suspense } from "react";
import { PedidoDetalhe } from "@/components/pedidos/PedidoDetalhes";

export default function Page(){
    return (
        <Suspense fallback={<p>Carregando</p>}>
            <PedidoDetalhe />
        </Suspense>
    );
}