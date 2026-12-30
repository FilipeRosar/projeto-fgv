"use client";

import { useState, type FormEvent } from "react";
import { Button } from "@/components/ui/Button";
import { Input } from "@/components/ui/Input";
import { produtoService } from "@/services/produto.service";
import type { CreateProdutoRequest } from "@/types/produto";

export function ProdutoForm() {
  const [nome, setNome] = useState("");
  const [preco, setPreco] = useState("");
  const [estoque, setEstoque] = useState("");

  const [salvando, setSalvando] = useState(false);
  const [error, setError] = useState("");
  const [success, setSuccess] = useState("");

  const [erros, setErros] = useState<
    Partial<Record<keyof CreateProdutoRequest, string>>
  >({});

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    setError("");
    setSuccess("");

    const novosErros: Partial<
      Record<keyof CreateProdutoRequest, string>
    > = {};

    if (!nome.trim() || nome.trim().length > 150) {
      novosErros.nome = "Informe um nome válido.";
    }

    if (
      !/^\d+(\.\d{1,2})?$/.test(preco) ||
      Number(preco) <= 0 ||
      Number(preco) > 999999.99
    ) {
      novosErros.preco = "Informe um preço válido.";
    }

    if (
      !estoque.trim() ||
      !Number.isInteger(Number(estoque)) ||
      Number(estoque) < 0 ||
      Number(estoque) > 2147483647
    ) {
      novosErros.estoque = "Informe um estoque válido.";
    }

    setErros(novosErros);

    if (Object.keys(novosErros).length > 0) return;

    setSalvando(true);

    try {
      const produto = await produtoService.create({
        nome: nome.trim(),
        preco: Number(preco),
        estoque: Number(estoque),
      });

      setSuccess(`Produto "${produto.nome}" cadastrado com sucesso!`);

      setNome("");
      setPreco("");
      setEstoque("");
    } catch (err) {
      setError(
        err instanceof Error ? err.message : "Erro ao cadastrar produto."
      );
    } finally {
      setSalvando(false);
    }
  }

  return (
    <form
      onSubmit={handleSubmit}
      noValidate
      className="space-y-5 rounded-xl border border-slate-200 bg-white p-6"
    >
      <Input
        id="nome"
        label="Nome do produto"
        value={nome}
        maxLength={150}
        error={erros.nome}
        onChange={(e) => setNome(e.target.value)}
      />

      <Input
        id="preco"
        label="Preço (R$)"
        type="number"
        min="0.01"
        step="0.01"
        value={preco}
        error={erros.preco}
        onChange={(e) => setPreco(e.target.value)}
      />

      <Input
        id="estoque"
        label="Estoque inicial"
        type="number"
        min={0}
        step={1}
        value={estoque}
        error={erros.estoque}
        onChange={(e) => setEstoque(e.target.value)}
      />

      {error && (
        <p role="alert" className="rounded-lg bg-red-50 p-3 text-red-700">
          {error}
        </p>
      )}

      {success && (
        <p role="status" className="rounded-lg bg-green-50 p-3 text-green-700">
          {success}
        </p>
      )}

      <Button type="submit" disabled={salvando}>
        {salvando ? "Cadastrando..." : "Cadastrar produto"}
      </Button>
    </form>
  );
}