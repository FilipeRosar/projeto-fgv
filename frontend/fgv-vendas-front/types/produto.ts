export interface ProdutoResponse{
    codProduto: number;
    nome: string;
    preco: number;
    estoque: number;
}
export interface CreateProdutoRequest{
    nome: string;
    preco: number;
    estoque: number;
}