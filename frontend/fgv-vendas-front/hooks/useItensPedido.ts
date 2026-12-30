import { useState } from "react";
import type { ItemPedidoRascunho } from "@/types/pedidos";
import type { ProdutoResponse } from "@/types/produto";

export function validarItem(item: ItemPedidoRascunho) {
  const quantidade = Number(item.quantidade);
  const preco = Number(item.precoUnitario);

  return {
    quantidade:
      !Number.isInteger(quantidade) || quantidade <= 0
        ? "Informe uma quantidade válida."
        : quantidade > item.estoque
          ? `Estoque máximo: ${item.estoque}.`
          : undefined,
    precoUnitario:
      !/^\d+(\.\d{1,2})?$/.test(item.precoUnitario) ||
      preco <= 0 ||
      preco > 999999.99
        ? "Informe um preço válido."
        : undefined,
  };
}

export function calcularSubtotal(item: ItemPedidoRascunho): number {
  const erros = validarItem(item);

  if (erros.quantidade || erros.precoUnitario) return 0;

  return (
    (Number(item.quantidade) * Math.round(Number(item.precoUnitario) * 100)) /
    100
  );
}

export function useItensPedido() {
  const [itens, setItens] = useState<ItemPedidoRascunho[]>([]);

  function adicionarProduto(produto: ProdutoResponse) {
    if (produto.estoque <= 0) return;

    setItens((atuais) => {
      if (atuais.some((item) => item.codProduto === produto.codProduto)) {
        return atuais;
      }

      return [
        ...atuais,
        {
          codProduto: produto.codProduto,
          nomeProduto: produto.nome,
          estoque: produto.estoque,
          quantidade: "1",
          precoUnitario: produto.preco.toFixed(2),
        },
      ];
    });
  }

  function removerItem(codProduto: number) {
    setItens((atuais) =>
      atuais.filter((item) => item.codProduto !== codProduto)
    );
  }

  function alterarItem(
    codProduto: number,
    campo: "quantidade" | "precoUnitario",
    valor: string
  ) {
    setItens((atuais) =>
      atuais.map((item) =>
        item.codProduto === codProduto ? { ...item, [campo]: valor } : item
      )
    );
  }

  const valorTotal =
    itens.reduce(
      (total, item) => total + Math.round(calcularSubtotal(item) * 100),
      0
    ) / 100;

  const podeFinalizar =
    itens.length > 0 &&
    itens.every((item) => {
      const erros = validarItem(item);
      return !erros.quantidade && !erros.precoUnitario;
    });

  return {
    itens,
    adicionarProduto,
    removerItem,
    alterarItem,
    valorTotal,
    podeFinalizar,
  };
}