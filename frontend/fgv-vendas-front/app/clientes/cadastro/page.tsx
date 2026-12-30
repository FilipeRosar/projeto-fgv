import { ClienteForm } from "@/components/clientes/ClienteForm";

export default function CadastroClientePage(){
    return (
        <section className="mx-auto max-w-2xl space-y-6">
            <h1 className="text-2xl font-bold">Cadastro de clientes</h1>
            <ClienteForm />
        </section>
    )
}