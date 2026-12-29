export interface ClienteResponse {
    codCliente: number;
    cnpj: string;
    nome: string;
    email: string;
    dataCadastro: string;
}
export interface CreateClienteRequest {
    cnpj: string;
    nome: string;
    email: string;
}