// Interfaces = "formato" dos dados que vêm da API (espelham os DTOs do C#).

export interface Token {
  token: string;
  expiraEm: string;
  nome: string;
}

export interface Aluno {
  id: number;
  nome: string;
  cpf: string;
  ra: string;
  validadeCarteirinha: string;
  email: string | null;
  totalEmprestimos: number;
  emprestimosEmAberto: number;
}

export interface AlunoEntrada {
  nome: string;
  cpf: string;
  ra: string;
  validadeCarteirinha: string | null;
  email: string | null;
}

export interface Livro {
  id: number;
  isbn: string;
  titulo: string;
  autor: string;
  quantidadeExemplares: number;
  exemplaresEmprestados: number;
  exemplaresDisponiveis: number;
}

export interface LivroEntrada {
  isbn: string;
  titulo: string;
  autor: string;
  quantidadeExemplares: number | null;
}

export interface Emprestimo {
  id: number;
  alunoId: number;
  alunoNome: string;
  alunoRa: string;
  livroId: number;
  livroTitulo: string;
  dataEmprestimo: string;
  dataPrevistaDevolucao: string;
  dataDevolucao: string | null;
  observacao: string | null;
  status: string;
  diasDeAtraso: number;
  multa: number;
}

export interface EmprestimoEntrada {
  alunoId: number | null;
  livroId: number | null;
  dataEmprestimo: string | null;
  dataPrevistaDevolucao: string | null;
  dataDevolucao: string | null;
  observacao: string | null;
}

export interface LivroMaisEmprestado {
  livroId: number;
  titulo: string;
  autor: string;
  totalEmprestimos: number;
}

export interface AlunoAtraso {
  alunoId: number;
  nome: string;
  ra: string;
  totalEmprestimos: number;
  atrasos: number;
  multa: number;
}

export interface RelatorioDevolucoes {
  inicio: string | null;
  fim: string | null;
  totalEmprestimos: number;
  devolvidos: number;
  devolvidosNoPrazo: number;
  devolvidosComAtraso: number;
  emAberto: number;
  emAbertoAtrasados: number;
  taxaNoPrazoPercentual: number;
  multaPorDia: number;
  multaTotal: number;
  livrosMaisEmprestados: LivroMaisEmprestado[];
  porAluno: AlunoAtraso[];
}
