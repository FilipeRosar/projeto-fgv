"use client";


import { useState, type FormEvent } from "react";
import { Button } from "@/components/ui/Button";
import { Input } from "@/components/ui/Input";
import { clienteService } from "@/services/cliente.service";
import { maskCnpj } from "@/utils/formatters";
import { isValidCnpj } from "@/utils/validators";
import type { CreateClienteRequest } from "@/types/cliente";

export function ClienteForm(){
    const [cnpj, setCnpj] = useState("");
    const [nome, setNome] = useState("");
    const [email, setEmail] = useState("");

    const [salvando, setSalvando] = useState(false);
    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");

    const [erros, setErros] = useState<Partial<Record<keyof CreateClienteRequest, string>>>({});

    async function handleSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();

        if(salvando) return;

        setError("");
        setSuccess("");

        const novosErros: Partial<Record<keyof CreateClienteRequest, string>> = {};

        if (!isValidCnpj(cnpj)){
            novosErros.cnpj = "Informe um CNPJ válido";
        }
        if (!nome.trim() || nome.trim().length > 150){
            novosErros.nome = "Informe um nome valido";
        }
        if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email.trim()) || email.trim().length > 150){
            novosErros.email = "Informe um e-mail válido";
        } 
        setErros(novosErros);

        if (Object.keys(novosErros).length > 0) return;

        setSalvando(true);

        try {
            const cliente = await clienteService.create({
                cnpj: cnpj.replace(/\D/g, ""),
                nome: nome.trim(),
                email: email.trim(),
            });
            setSuccess(`Cliente "${cliente.nome}" cadastrado com sucesso!`);

            setCnpj("");
            setNome("");
            setEmail("");
        } catch (err){
            setError(
                err instanceof Error ? err.message : "Erro ao cadastrar cliente"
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
                id="cnpj"
                label="CNPJ"
                placeholder="00.000.000/0000-00"
                inputMode="numeric"
                value={cnpj}
                error={erros.cnpj}
                onChange={(e) => setCnpj(maskCnpj(e.target.value))}
            />
            <Input 
                id="nome"
                label="Nome do cliente"
                value={nome}
                maxLength={150}
                error={erros.nome}
                onChange={(e) => setNome(e.target.value)}
            />

            <Input 
                id="email"
                label="E-mail"
                type="email"
                value={email}
                maxLength={150}
                error={erros.email}
                onChange={(e) => setEmail(e.target.value)}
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
                {salvando ? "Cadastrando..." : "Cadastrar cliente"}
            </Button>
        </form>
    );
}