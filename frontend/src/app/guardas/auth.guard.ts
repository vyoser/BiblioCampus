import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../servicos/auth.service';

/** R9: guarda de rota — sem login (ou com token vencido), volta para a tela de login. */
export const authGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  return auth.estaLogado() ? true : router.createUrlTree(['/login']);
};
