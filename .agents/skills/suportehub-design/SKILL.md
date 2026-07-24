---
name: suportehub-design
description: Especificações completas de design UI/UX, sistema de cores, tipografia, layout e componentes do Suporte Hub (VectorOps - /atendimentos).
---

# Suporte Hub - Especificações de Design UI/UX

Este guia documenta todo o design system, padrões visuais, tokens de cores, tipografia, estrutura de layout e componentes do **Suporte Hub** (`https://suportehub.vectorops.com.br/atendimentos`), extraídos via análise DOM e inspeção de interface.

---

## 1. Visão Geral e Conceito Visual

- **Estilo**: Dark Mode Corporativo Premium / Modern Dashboard.
- **Filosofia Visual**: Design limpo, de alto contraste para ambientes operacionais de suporte em tempo real. Utiliza cards semi-transparentes (`glassmorphism` sutil em fundo escuro), cantos arredondados suavizados (`rounded-2xl` e `rounded-lg`) e micro-interações de clique/hover.
- **Foco de UX**: Facilidade de identificação de status de chamados, visualização ágil de métricas e navegação rápida através de ícones laterais e ações no cabeçalho.

---

## 2. Palette de Cores & Tokens de Design

### Cores Principais
| Token / Elemento | Valor / Classe | Descrição de Uso |
| :--- | :--- | :--- |
| **Primary Brand / Accent** | `#940009` (Crimson Red) | Botão "+ Novo Atendimento", destaques ativos no menu, borda de foco em inputs (`focus:border-[#940009]`), e estado hover de ação destrutiva/logout. |
| **Secondary Accent** | `#104D73` (Deep Blue) | Botão "Meus Atendimentos" no cabeçalho. |
| **Background Principal** | `#0D0E11` / `#121214` | Fundo escuro fosco da aplicação. |
| **Card / Container Background** | `rgba(255, 255, 255, 0.05)` (`bg-white/5`) | Fundo de estatísticas, cards de chamados e campos de entrada de texto. |
| **Card Hover State** | `rgba(255, 255, 255, 0.10)` (`hover:bg-white/10`) | Destaque hover em itens interativos, cards e listas de busca. |
| **Bordas Sutis** | `rgba(255, 255, 255, 0.05)` a `0.10` (`border-white/5`, `border-white/10`) | Divisões de cards e caixas de diálogo. |

### Texto e Ícones
| Token | Valor / Classe | Aplicação |
| :--- | :--- | :--- |
| **Texto Primário / Títulos** | `#FFFFFF` (`text-white`) | Título principal, textos de botões ativos, números em destaque. |
| **Texto Secundário / Subtítulos** | `#CCCCCC` / `text-gray-300` | Subtítulo do cabeçalho, rótulos de métricas e informações secundárias. |
| **Texto Muted / Placeholders** | `#888888` / `text-gray-500` | Ícones inativos, timestamps e textos desabilitados/secundários. |
| **Ícone Ativo no Menu** | `#940009` com container destacado | Destaque do módulo ativo (ex: Atendimentos/Headset). |

---

## 3. Tipografia

- **Font Family**: Modern Sans-Serif (`Inter`, `Roboto` ou `system-ui`).
- **Hierarquia de Tamanhos e Pesos**:
  - **Título da Página**: `text-2xl` a `text-3xl` (~24px - 30px), `font-bold`, `text-white`.
  - **Subtítulo da Página**: `text-sm` (~14px), `font-normal`, `text-gray-400`.
  - **Badges de Seção**: `text-xs` (~12px), `font-bold`, `uppercase`, `tracking-wider`.
  - **Botões de Ação Principais**: `text-sm` (~14px), `font-semibold` / `font-bold`, `text-white`.
  - **Métricas e Números**: `text-xl` a `text-2xl`, `font-bold`, `text-white`.
  - **Textos de Cards e Detalhes**: `text-xs` (12px) e `text-sm` (14px).

---

## 4. Arquitetura de Layout

### A. Sidebar Lateral (Fixed Left Navigation)
- **Posição**: Fixa no lado esquerdo (`sticky` / `fixed`), altura total da tela (`h-screen`).
- **Largura**: Compacta (~64px) focada em ícones intuitivos dispostos verticalmente.
- **Estrutura Interna**:
  - **Topo**: Ícone/Logo da aplicação (chave inglesa / configurações dentro de quadrado destacado).
  - **Navegação Principal**:
    - Início (Home)
    - Gráficos / Analytics
    - Atendimentos / Suporte (Ícone de Fone de Ouvido destacado em Crimson Red `#940009`)
    - Relatórios / Desempenho
  - **Ferramentas e Cadastros**:
    - Configurações de Atendimento
    - Dispositivos / Telas
    - Documentos / Modelos
    - Relatórios Exportáveis
    - Downloads
  - **Rodapé da Sidebar**:
    - Usuário / Perfil
    - Configurações Gerais
    - Avatar do atendente
    - Botão de Logout com hover avermelhado (`hover:bg-[#940009]/10`, `hover:text-[#940009]`).

### B. Cabeçalho da Página (Header)
- **Layout**: Flexbox horizontal (`flex justify-between items-center w-full mb-8`).
- **Esquerda**:
  - Título: `Atendimentos`
  - Subtítulo: `Controle de fluxos e chamados ativos.`
- **Direita**:
  - Botão **"Meus Atendimentos"**: Fundo azul escuro `#104D73`, ícone de histórico, texto em negrito.
  - Botão **"+ Novo Atendimento"**: Fundo carmesim `#940009`, ícone de adição, texto em negrito.

### C. Dashboard de Métricas (Stats Row)
- **Grid de Cards**: Linha horizontal com 4 a 6 cards de resumo estatístico (`Total Geral`, `Hoje`, `No Mês`, `Encerrados`, `Cancelados`, `Tempo Médio`).
- **Estilização**: `bg-white/5 border border-white/5 rounded-xl p-4 text-center`.

### D. Seções de Chamados ("Meus Atendimentos" e "Atendimentos em Aberto")
- **Divisor de Seção**:
  - Badge em formato de pílula (`rounded-full bg-white/5 border border-white/10 px-4 py-1.5`).
  - Texto em caixa alta com ícone ilustrativo (ex: `MEUS ATENDIMENTOS` ou `ATENDIMENTOS EM ABERTO`).
  - Linha horizontal fina estendendo-se ao lado do badge.
- **Cards de Chamados**:
  - Layout horizontal em carrossel (`flex gap-6 overflow-x-auto custom-scrollbar snap-x`) para "Meus Atendimentos".
  - Grid/Lista organizada para "Atendimentos em Aberto".

---

## 5. Componentes e Micro-interações

### Botões Principais (Pill Buttons)
```css
/* Exemplo de botão estilo Suporte Hub */
.btn-primary-hub {
  background-color: #940009;
  color: #ffffff;
  font-weight: 700;
  font-size: 0.875rem;
  padding: 0.625rem 1.25rem;
  border-radius: 1rem; /* rounded-2xl */
  display: inline-flex;
  align-items: center;
  gap: 0.5rem;
  transition: all 0.2s ease-in-out;
  cursor: pointer;
}

.btn-primary-hub:hover {
  filter: brightness(1.1);
}

.btn-primary-hub:active {
  transform: scale(0.95); /* active:scale-95 */
}
```

### Modais e Diálogos de Busca (Ex: "Buscar Cliente")
- **Overlay**: Fundo escurecido semi-transparente (`bg-black/70 backdrop-blur-sm`).
- **Container**: Caixas centralizadas com `rounded-2xl`, background `bg-[#18181b]` ou `bg-white/5` com borda sutil.
- **Campo de Busca**:
  - Classe: `w-full bg-white/5 border border-white/10 rounded-2xl pl-12 pr-4 py-4 text-white placeholder-gray-500`.
  - Estado de Foco: `focus:outline-none focus:border-[#940009] transition-colors`.
- **Lista de Resultados**:
  - Container com scroll customizado: `h-[400px] overflow-y-auto pr-2 custom-scrollbar`.
  - Item interativo: `w-full flex items-center justify-between p-4 bg-white/5 hover:bg-white/10 border border-white/5 rounded-2xl transition-all`.

---

## 6. Regras para Reprodução do Design em Código

Ao desenvolver novas telas ou refatorar o Suporte Hub:
1. **Sempre utilizar Dark Mode** com paleta base escurecida e `bg-white/5` para elementos de card.
2. **Utilizar bordas suaves** (`rounded-2xl` para cards e botões principais; `rounded-lg` para itens de sidebar).
3. **Manter o Vermelho Carmesim (`#940009`)** para ações primárias, focos ativas e destaques do sistema.
4. **Manter o Azul Profundo (`#104D73`)** para visualizações secundárias ou filtros ativos (ex: "Meus Atendimentos").
5. **Aplicar a animação `active:scale-95`** nos botões principais para feedback tátil de clique.
6. **Usar rótulos em Badges Pílula (`rounded-full`)** para divisões de seções no dashboard.
