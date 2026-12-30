"use client";

import Link from "next/link";
import { useParams } from "next/navigation";
import { usePedidoDetalhe } from "@/hooks/usePedidoDetalhe";
import {
  formatCurrency,
  formatCnpj,
  formatDate,
} from "@/utils/formatters";

export function PedidoDetalhe() {
    const { id } = useParams<{ id: string }>();
    const codPedido = Number(id);

    if (!Number.isSafeInteger(codPedido) || codPedido <= 0) {
        return <p className="text-red-600">Pedido inválido.</p>;
    }

    return (
        <PedidoDetalheContent key={codPedido} codPedido={codPedido} />
    );
    }

    function PedidoDetalheContent({
        codPedido,
        }: {
        codPedido: number;
        }) {
  const { pedido, loading, error } = usePedidoDetalhe(codPedido);

  return (
    <section className="space-y-6">
      <div className="flex items-center justify-between">
        <h1 className="text-2xl font-bold">
          Pedido #{codPedido}
        </h1>

        <Link href="/" className="text-blue-600">
          Voltar
        </Link>
      </div>

      {loading && <p role="status">Carregando pedido...</p>}

      {error && (
        <p role="alert" className="rounded-lg bg-red-50 p-4 text-red-700">
          {error}
        </p>
      )}

      {pedido && (
        <>
          <div className="rounded-xl border border-slate-200 bg-white p-5">
            <h2 className="mb-3 text-lg font-semibold">Cliente</h2>

            <p>Nome: {pedido.nomeCliente}</p>
            <p>CNPJ: {formatCnpj(pedido.cnpj)}</p>
            <p>E-mail: {pedido.email}</p>
            <p>Data: {formatDate(pedido.dataPedido)}</p>
          </div>

          <div className="overflow-x-auto rounded-xl border border-slate-200 bg-white">
            <table className="w-full text-left text-sm">
              <thead className="border-b bg-slate-50">
                <tr>
                  <th className="p-4">Produto</th>
                  <th className="p-4">Quantidade</th>
                  <th className="p-4">Preço unitário</th>
                  <th className="p-4">Subtotal</th>
                </tr>
              </thead>

              <tbody>
                {pedido.itens.map((item) => (
                  <tr
                    key={item.codProduto}
                    className="border-b border-slate-100"
                  >
                    <td className="p-4">{item.nomeProduto}</td>
                    <td className="p-4">{item.quantidade}</td>
                    <td className="p-4">
                      {formatCurrency(item.precoUnitario)}
                    </td>
                    <td className="p-4">
                      {formatCurrency(item.subtotal)}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          <div className="rounded-xl border border-slate-200 bg-white p-5 text-right">
            <p className="text-slate-500">Valor total</p>
            <p className="text-2xl font-bold text-blue-600">
              {formatCurrency(pedido.valorTotal)}
            </p>
          </div>
        </>
      )}
    </section>
  );
}