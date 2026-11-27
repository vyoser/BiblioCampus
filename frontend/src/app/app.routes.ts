import { Routes } from '@angular/router';
import { authGuard } from './guardas/auth.guard';
import { AlunoDetalhe } from './paginas/alunos/aluno-detalhe';
import { AlunoForm } from './paginas/alunos/aluno-form';
import { AlunosLista } from './paginas/alunos/alunos-lista';
import { EmprestimoForm } from './paginas/emprestimos/emprestimo-form';
import { EmprestimosLista } from './paginas/emprestimos/emprestimos-lista';
import { LivroForm } from './paginas/livros/livro-form';
import { LivrosLista } from './paginas/livros/livros-lista';
import { Login } from './paginas/login/login';
import { RelatorioDevolucoesPagina } from './paginas/relatorio/relatorio-devolucoes';

export const routes: Routes = [
  { path: 'login', component: Login },
  {
    // Todas as rotas abaixo exigem login (guarda de rota)
    path: '',
    canActivate: [authGuard],
    children: [
      { path: 'emprestimos', component: EmprestimosLista },
      { path: 'emprestimos/novo', component: EmprestimoForm },
      { path: 'emprestimos/:id/editar', component: EmprestimoForm },
      { path: 'alunos', component: AlunosLista },
      { path: 'alunos/novo', component: AlunoForm },
      { path: 'alunos/:id', component: AlunoDetalhe },
      { path: 'alunos/:id/editar', component: AlunoForm },
      { path: 'livros', component: LivrosLista },
      { path: 'livros/novo', component: LivroForm },
      { path: 'livros/:id/editar', component: LivroForm },
      { path: 'relatorio', component: RelatorioDevolucoesPagina },
      { path: '', pathMatch: 'full', redirectTo: 'emprestimos' },
    ],
  },
  { path: '**', redirectTo: '' },
];
