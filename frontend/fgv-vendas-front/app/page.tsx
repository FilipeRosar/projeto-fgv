"use client"


import Link from "next/link";
import { usePedidos } from "@/hooks/usePedidos";
import {
  formatCurrency,
  formatDate,
  formatCnpj,
} from "@/utils/formatters";
import { PedidoFilters } from "@/components/pedidos/PedidoFilters";
import { useState } from "react";
import { Button } from "@/components/ui/Button";
import { NovoPedidoModal } from "@/components/pedidos/NovoPedidoModal";

export default function Home() {

  const { pedidos, loading, error, aplicarFiltros } = usePedidos();
  const [modalOpen, setModalOpen] = useState(false);

  return (
   <section className="space-y-6">
    <div className="flex items-center justify-between">
      <h1 className="text-2xl font-bold">Pedidos</h1>
      <Button onClick={() => setModalOpen(true)}>
        + Novo Pedido
      </Button>
    </div>
    {modalOpen && (
      <NovoPedidoModal onClose={() => setModalOpen(false)}/>
    )}
    <PedidoFilters onFiltrar={aplicarFiltros} />
    {loading && (
      <p role="status">Carregando pedidos...</p>
    )}
    {error && (
      <p role="alert" className="rounded-lg bg-red-50 p-4 text-red-700">
        {error}
      </p>
    )}
    {!loading && !error && (
      <div className="overflow-x-auto rounded-xl border border-slate-200 bg-white">
        <table className="w-full text-left text-sm">
          <thead className="border-b bg-slate-50 text-slate-600">
            <tr>
              <th className="p-4">Pedido</th>
              <th className="p-4">Cliente</th>
              <th className="p-4">CNPJ</th>
              <th className="p-4">Data</th>
              <th className="p-4">Valor Total</th>
              <th className="p-4">Ações</th>
            </tr>
          </thead>

          <tbody>
            {pedidos.map((pedido) => (
              <tr key={pedido.codPedido}
              className="border-b border-slate-100">
                <td className="p-4">#{pedido.codPedido}</td>
                <td className="p-4">{pedido.nomeCliente}</td>
                <td className="p-4">{formatCnpj(pedido.cnpj)}</td>
                <td className="p-4">{formatDate(pedido.dataPedido)}</td>
                <td className="p-4 font-medium">
                  {formatCurrency(pedido.valorTotal)}
                </td>
                <td className="p-4">
                  <Link
                    href={`/pedidos/${pedido.codPedido}`}
                    className="font-medium text-blue-600 hover:underline">
                      Detalhes
                    </Link>
                </td>
              </tr>
            ))}
            {pedidos.length === 0 && (
              <tr>
                <td colSpan={6} className="p-8 text-center text-slate-500">
                  Nenhum pedido encontrado.
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>
    )}
   </section>
  );
}
