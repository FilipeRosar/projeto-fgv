"use client";

import Link from "next/link";
import { Suspense, useState } from "react";
import { useSearchParams, useRouter } from "next/navigation";
import { useDadosNovoPedido } from "@/hooks/useDadosNovoPedido";
import { formatCurrency, formatCnpj } from "@/utils/formatters";
import { Button } from "@/components/ui/Button";
import { Modal } from "@/components/ui/Modal";
import { pedidoService } from "@/services/pedido.service";
import type { PedidoCreatedResponse } from "@/types/pedidos";
import { Input } from "@/components/ui/Input";
import {
  useItensPedido,
  validarItem,
  calcularSubtotal,
} from "@/hooks/useItensPedido";

function NovoPedidoContent() {
  const searchParams = useSearchParams();
  const codCliente = Number(searchParams.get("codCliente"));

  if (!Number.isSafeInteger(codCliente) || codCliente <= 0) {
    return (
      <div className="space-y-4">
        <p className="text-red-600">Cliente inválido.</p>

        <Link href="/" className="text-blue-600">
          Voltar aos pedidos
        </Link>
      </div>
    );
  }

  return (
    <PedidoForm key={codCliente} codCliente={codCliente} />
  );
}

function PedidoForm({ codCliente }: { codCliente: number }) {
    const router = useRouter();
    const { cliente, produtos, loading, error } =
        useDadosNovoPedido(codCliente);
    const {
        itens,
        adicionarProduto,
        removerItem,
        alterarItem,
        valorTotal,
        podeFinalizar,
        } = useItensPedido();
    const [confirmacaoOpen, setConfirmacaoOpen] = useState(false);
    const [salvando, setSalvando] = useState(false);
    const [erroSalvar, setErroSalvar] = useState<string | null>(null);
    const [pedidoCriado, setPedidoCriado] = useState<PedidoCreatedResponse | null>(null);
  
    async function confirmarPedido() {
        if (!podeFinalizar || salvando || pedidoCriado) return;

        setSalvando(true);
        setErroSalvar(null);

        try {
            const response = await pedidoService.create({
            codCliente,
            itens: itens.map((item) => ({
                codProduto: item.codProduto,
                quantidade: Number(item.quantidade),
                precoUnitario: Number(item.precoUnitario),
            })),
            });

            setPedidoCriado(response);
        } catch (err) {
            setErroSalvar(
            err instanceof Error ? err.message : "Erro ao criar pedido."
            );
        } finally {
            setSalvando(false);
        }
        }

        function fecharConfirmacao() {
        if (salvando) return;

        if (pedidoCriado) {
            router.replace("/");
            return;
        }

  setConfirmacaoOpen(false);
    }
  if (loading) return <p>Carregando dados...</p>;

  if (error) return <p role="alert" className="text-red-600">{error}</p>;

  return (
    <section className="space-y-6">
      <div className="flex items-center justify-between">
        <h1 className="text-2xl font-bold">Novo pedido</h1>

        <Link href="/" className="text-blue-600">
          Voltar
        </Link>
      </div>

      {cliente && (
        <div className="rounded-xl border border-slate-200 bg-white p-5">
          <h2 className="font-semibold">{cliente.nome}</h2>
          <p className="text-sm text-slate-500">
            {formatCnpj(cliente.cnpj)}
          </p>
          <p className="text-sm text-slate-500">{cliente.email}</p>
        </div>
      )}

      <h2 className="text-lg font-semibold">Produtos</h2>

      <div className="overflow-x-auto rounded-xl border border-slate-200 bg-white">
        <table className="w-full text-left text-sm">
          <thead className="border-b bg-slate-50">
            <tr>
              <th className="p-4">Produto</th>
              <th className="p-4">Preço</th>
              <th className="p-4">Estoque</th>
              <th className="p-4">Disponibilidade</th>
              <th className="p-4">Ações</th>
            </tr>
          </thead>

          <tbody>
            {produtos.map((produto) => (
              <tr
                key={produto.codProduto}
                className="border-b border-slate-100"
              >
                <td className="p-4">{produto.nome}</td>
                <td className="p-4">{formatCurrency(produto.preco)}</td>
                <td className="p-4">{produto.estoque}</td>
                <td className="p-4">
                  {produto.estoque > 0 ? (
                    <span className="text-green-700">Disponível</span>
                  ) : (
                    <span className="text-red-600">Sem estoque</span>
                  )}
                </td>
                <td className="p-4">
                    <Button
                        disabled={
                        produto.estoque <= 0 ||
                        itens.some((item) => item.codProduto === produto.codProduto)
                        }
                        onClick={() => adicionarProduto(produto)}
                    >
                        Adicionar
                    </Button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
     <div className="space-y-4 pb-28">
  <h2 className="text-lg font-semibold">Itens do pedido</h2>

        {itens.length === 0 && (
            <p className="text-slate-500">Nenhum produto adicionado.</p>
        )}

        {itens.map((item) => {
            const erros = validarItem(item);

            return (
            <div
                key={item.codProduto}
                className="grid items-start gap-4 rounded-xl border border-slate-200 bg-white p-4 md:grid-cols-4"
            >
                <div>
                <p className="font-semibold">{item.nomeProduto}</p>
                <p className="text-sm text-slate-500">
                    Estoque: {item.estoque}
                </p>
                </div>

                <Input
                id={`quantidade-${item.codProduto}`}
                label="Quantidade"
                type="number"
                min={1}
                max={item.estoque}
                value={item.quantidade}
                error={erros.quantidade}
                onChange={(e) =>
                    alterarItem(item.codProduto, "quantidade", e.target.value)
                }
                />

                <Input
                id={`preco-${item.codProduto}`}
                label="Preço unitário"
                type="number"
                min="0.01"
                step="0.01"
                value={item.precoUnitario}
                error={erros.precoUnitario}
                onChange={(e) =>
                    alterarItem(item.codProduto, "precoUnitario", e.target.value)
                }
                />

                <div className="space-y-2">
                <p className="font-semibold">
                    {erros.quantidade || erros.precoUnitario
                    ? "—"
                    : formatCurrency(calcularSubtotal(item))}
                </p>

                <Button
                    variant="danger"
                    onClick={() => removerItem(item.codProduto)}
                >
                    Remover
                </Button>
                </div>
            </div>
            );
        })}
        </div>

        <footer className="fixed inset-x-0 bottom-0 z-20 border-t border-slate-200 bg-white p-5">
        <div className="mx-auto flex max-w-7xl items-center justify-between">
            <div>
            <p className="text-sm text-slate-500">Valor total</p>
            <p className="text-2xl font-bold text-blue-600">
                {formatCurrency(valorTotal)}
            </p>
            <Button
            disabled={!podeFinalizar || salvando || !!pedidoCriado}
            onClick={() => {
                setErroSalvar(null);
                setConfirmacaoOpen(true);
            }}>Finalizar pedido
            </Button>
            </div>

            {itens.length > 0 && !podeFinalizar && (
            <p className="text-sm text-red-600">
                Corrija os itens inválidos.
            </p>
            )}
        </div>
        </footer>
        {confirmacaoOpen && (
        <Modal
            open={true}
            title={pedidoCriado ? "Pedido criado" : "Confirmar pedido"}
            onClose={fecharConfirmacao}
        >
            <div className="space-y-4">
            {pedidoCriado ? (
                <>
                <p className="font-medium text-green-700">
                    Pedido #{pedidoCriado.codPedido} criado com sucesso!
                </p>

                <p>
                    Total: {formatCurrency(pedidoCriado.valorTotal)}
                </p>

                <Button onClick={fecharConfirmacao}>
                    Voltar aos pedidos
                </Button>
                </>
                ) : (
            <>
            <p>Deseja confirmar este pedido?</p>

            <p>Cliente: {cliente?.nome}</p>

            <p className="text-xl font-bold">
                {formatCurrency(valorTotal)}
            </p>

            {erroSalvar && (
                <p role="alert" className="text-red-600">
                {erroSalvar}
                </p>
            )}

            <div className="flex justify-end gap-2">
                <Button
                variant="secondary"
                disabled={salvando}
                onClick={fecharConfirmacao}
                >
                Cancelar
                </Button>

                <Button
                disabled={salvando || !podeFinalizar}
                onClick={confirmarPedido}
                >
                {salvando ? "Salvando..." : "Confirmar pedido"}
                </Button>
            </div>
            </>
        )}
        </div>
    </Modal>
    )}
    </section>
  );
}

export default function NovoPedidoPage() {
  return (
    <Suspense fallback={<p>Carregando...</p>}>
      <NovoPedidoContent />
    </Suspense>
  );
}