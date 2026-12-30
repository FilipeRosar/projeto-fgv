import { ProdutoForm } from "@/components/produtos/ProdutoForm";

export default function CadastroProdutoPage(){
    return (
        <section className="mx-auto max-w-2xl space-y-6">
            <h1 className="text-2xl font-bold"> Cadastro de produtos</h1>
            <ProdutoForm />
        </section>
    )
}