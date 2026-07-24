---
name: qa-tester
description: Especialista em garantia de qualidade (QA), testes funcionais, auditoria de UI/UX, usabilidade, validação de nomenclatura e integridade de software.
---

# Guia de Garantia de Qualidade (QA & Usability Auditor)

Este guia define a metodologia de teste, auditoria de usabilidade e checklist de validação de interface para o **Printer Installer Hub**.

---

## 1. Princípios de Auditoria de QA & UI/UX

### A. Clareza Semântica e Nomenclatura
- Todos os rótulos de botões, títulos, badges e textos devem refletir **com precisão de domínio** a função que executam no software.
- Evitar nomenclaturas genéricas ou copiadas de outros contextos (ex: botões de suporte a chamados não devem ser chamados de "Meus Atendimentos" quando a função é gerenciar impressoras).

### B. Consistência de Tema Visual (Dark Mode Estrito)
- **Zero Elementos Brancos Não Intencionais**: Nenhum controle WPF padrão (`ScrollViewer`, `ComboBox Popup`, `ListBoxItem`, `GridViewColumnHeader`, `TextBox`, `ProgressBar`, `ScrollBar`) deve manter o fundo branco ou gradiente prateado/cinza padrão do sistema Windows.
- **Harmonia de Cores**:
  - Background Base: `#0D0E11`
  - Cards & Seções: `#17191D` (`bg-white/5` equivalente em WPF)
  - Elementos Ativos / Destaques Primários: `#940009` (Crimson Red)
  - Elementos Secundários / Sincronização: `#104D73` (Deep Blue)
  - Bordas Sutis: `#262930`

### C. Testes Funcionais e Resiliência
- **Manipulação de Erros**: Nenhum clique deve causar crash não tratado na aplicação.
- **Estados Desabilitados**: Botões sem contexto (ex: "Excluir Impressora" sem seleção) devem ficar visivelmente desabilitados com opacidade reduzida.
- **Feedback ao Usuário**: Todas as ações assíncronas (download de driver, ping de rede, purge de spooler) devem exibir spinner ou texto de progresso.

---

## 2. Checklist de Inspeção de Interface (UI Audit Checklist)

- [ ] **Cabeçalho**: Os botões de ação superior possuem rótulos claros para a aplicação (ex: `+ Adicionar Impressora` e `Sincronizar Drivers ↺`)?
- [ ] **ListBox & ComboBoxes**: Os menus suspensos e listas de seleção possuem fundos escuros `#090A0C` ou `#17191D` sem popups brancos?
- [ ] **ScrollBars**: As barras de rolagem verticais e horizontais foram estilizadas com tema escuro discreto?
- [ ] **Modais e Overlays**: As caixas de diálogo possuem transparência fosca sem bordas brancas sobressalentes?
- [ ] **Textos Muted & Placeholders**: Todos os textos secundários possuem contraste mínimo adequado para leitura em telas escuras (`#94A3B8`)?
