
export function isValidCnpj(value: string): boolean {
    const cnpj = value.replace(/\D/g, "");

    if (cnpj.length !== 14 ||  /^(\d)\1{13}$/.test(cnpj)){
        return false;
    }
    function calcularDigito(digits: string, pesos: number[]){
        const soma = pesos.reduce(
            (total, peso, index) => total + Number(digits[index]) * peso, 0
        );

        const resto = soma % 11;

        return resto < 2 ? 0 : 11 - resto;
    }
    const primeiro = calcularDigito(
        cnpj.slice(0,12),
        [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2]
    );
    const segundo = calcularDigito(
        cnpj.slice(0,12) + primeiro,
        [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2]
    );

    return cnpj.endsWith(`${primeiro}${segundo}`)
}