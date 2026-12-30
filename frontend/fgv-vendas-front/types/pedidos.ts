export interface CreateItemPedidoRequest {
    codProduto: number;
    quantidade: number;
    precoUnitario: number;
}

export interface CreatePedidoRequest{
    codCliente: number;
    itens: CreateItemPedidoRequest[];
}

export interface ItemPedidoResponse{
    codProduto: number;
    nomeProduto: string;
    quantidade: number;
    precoUnitario: number;
    subtotal: number;
}
export interface PedidoCreatedResponse{
    codPedido: number;
    codCliente: number;
    dataPedido: string;
    valorTotal: number;
}
export interface PedidoResumoResponse{
    codPedido: number;
    codCliente: number;
    nomeCliente: string;
    cnpj: string;
    dataPedido: string;
    valorTotal: number;
}
export interface PedidoDetalheResponse extends PedidoResumoResponse{
    email: string;
    itens: ItemPedidoResponse[];
}
export interface PedidoFiltros{
    codCliente?: number;
    dataInicio?: string;
    dataFim?: string;
}
export interface ItemPedidoRascunho{
    codProduto: number;
    nomeProduto: string;
    estoque: number;
    quantidade: string;
    precoUnitario: string;
}