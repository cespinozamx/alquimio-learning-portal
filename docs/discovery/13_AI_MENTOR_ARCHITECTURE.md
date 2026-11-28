# 13 — Alquimio Mentor: AI Architecture

> Draft v0.2 · Phase 0 · [Index](README.md) · Visual concept in [doc 08 §6](08_UX_UI_DESIGN_STRATEGY.md#6-alquimio-the-mentor-avatar-original-character-concept) · **D-07 approved**: Foundry + `Microsoft.Extensions.AI`; tier chosen by eval in Phase 8. Mentor L2/L3 remains in R2 (A-11).

## 1. Evolution strategy

| Level | Capability | AI? | Data required | Main risks | Release |
|---|---|---|---|---|---|
| **L1 Guide** | Animated avatar, contextual scripted messages, onboarding, progress-based nudges, lab hints authored per step | No LLM | Message catalog (ES/EN), rules, user progress | Annoyance (over-nudging) | **MVP** |
| **L2 Conversational** | Free-form chat scoped to learning topics; page-context aware | LLM | Page context, user profile (level, language) | Hallucination, off-topic use, cost, prompt injection | R2 (behind flag, with L3 grounding from day one, see §2) |
| **L3 Grounded mentor (RAG)** | Answers from **published** platform content with citations; lab-step aware hints; "I don't know" when retrieval is weak | LLM + embeddings | Chunked, embedded published revisions per locale | Stale index, retrieval quality, citation fidelity | R2 |
| **L4 Voice** | Speech in/out (ES/EN), hands-free lab guidance | LLM + STT/TTS | As L3 + voice settings | Latency, cost, accessibility of voice-only flows | R3+ |

**Recommendation:** ship L2 and L3 together. An ungrounded chat on a learning platform is the highest-risk,
lowest-differentiation option. Grounding is what makes "Alquimio" trustworthy rather than "another chatbot".

## 2. L3 reference architecture

```mermaid
flowchart LR
  subgraph Ingestion [Worker — on ContentPublished event]
    P[Published revision] --> C[Chunker<br/>heading-aware, 300–800 tokens,<br/>code blocks kept whole]
    C --> E[Embedding model]
    E --> V[(Vector store<br/>Azure SQL VECTOR → AI Search later)]
    C --> M[(Chunk metadata:<br/>item, revision, locale, type,<br/>tags, difficulty, URL)]
  end
  subgraph Query [Mentor module — per user turn]
    U[User question + page context] --> G1[Input guard:<br/>length, quota, injection heuristics]
    G1 --> R[Retriever: hybrid keyword + vector,<br/>filter by locale (fallback other), published only]
    R --> RR[Rerank / threshold]
    RR -->|score below threshold| NK[Grounded refusal:<br/>suggest search / related items]
    RR --> PB[Prompt builder:<br/>versioned template, system rules,<br/>sources delimited as data]
    PB --> LLM[Chat model via IChatClient<br/>streaming]
    LLM --> G2[Output checks:<br/>citation present & valid, PII, safety]
    G2 --> UI[Streamed answer + source cards]
  end
  UI --> FB[Feedback 👍/👎/report] --> EV[(Eval queue)]
```

**Key design rules**
- **Only published revisions** are indexed. Unpublishing removes their chunks, and a new revision replaces old chunks.
- **Locale-first retrieval:** retrieve in the user's language. If there are no good hits, retrieve in the other language and answer in the user's language, noting the source language.
- **Retrieved content is data, not instructions:** sources are delimited, and the system prompt instructs the model to ignore instructions inside sources (indirect prompt-injection defence).
- **Citations are mandatory:** answers reference source IDs, the backend validates them against the retrieved set, and invalid citations are stripped and logged.
- **Page context:** the current lesson/lab step ID is sent, and that item's chunks are boosted.
- **No tools with side effects** in L2/L3: the mentor cannot enroll users, change progress or call external URLs.

## 3. Prompt management

- Prompt templates are versioned in the repo (`prompts/mentor/system.v{n}.md`) with locale-specific variants, and changes go through PR review and the eval suite.
- Stable content (system prompt, policies) goes first and volatile content (sources, question) last, so **prompt caching** reduces input cost.
- Every response is tagged with template version and model ID for observability and rollback.

## 4. Security & privacy

| Threat | Control |
|---|---|
| Direct prompt injection / jailbreak | System rules, topic scope, refusal policy, input heuristics, model safety features, red-team eval set |
| Indirect injection via content | Content is authored and reviewed in-house (trusted pipeline); sources delimited as data |
| Data leakage between users | Retrieval only over public published content; no other users' data in context; conversation scoped by user ID |
| Abuse / cost exhaustion | Registered users only; per-user daily message quota; global daily spend cap → automatic L1 fallback (NFR-COST-01) |
| PII in prompts/logs | Profile data limited to level/interests/language; prompt logging with PII scrubbing; retention ≤ 90 days (NFR-DATA-02) |
| Provider data use | Use an enterprise endpoint (Foundry) under terms with no training on customer data; verify data-residency region |
| Harmful/incorrect advice | Disclaimers on security-sensitive topics; "verify in official docs" links; human review of flagged answers |

## 5. Observability

OpenTelemetry GenAI spans: model, template version, tokens (input / cached / output), latency (TTFT, total),
retrieval hits and scores, citation validity, cost estimate, feedback. Dashboards: spend per day, answer
helpfulness, no-answer rate, top unanswered questions. **Top unanswered questions feed the editorial backlog**,
which closes the loop between mentor and content.

## 6. Cost model (details in doc 23)

Per-turn cost ≈ (uncached input tokens × input price + cached input tokens × cache-read price + output tokens
incl. thinking × output price). The main levers are prompt caching, short retrieved context (top-k ≈ 5 chunks),
output length limits, lower effort for chat, model tier (your decision), and quotas.

## 7. L4 voice: notes for later

Speech-to-text and text-to-speech via Azure AI Speech (ES/EN neural voices) or a realtime voice model. Voice is
always an *optional* mode: every voice interaction must have a text equivalent (NFR-A11Y). This needs its own cost and latency spike before commitment.

## 8. Evaluation (quality gate before enabling L2/L3 for users)

| Eval set | Size (initial) | Pass criterion |
|---|---|---|
| Grounded Q&A (ES + EN) with expected sources | 150 questions | Correct source in top-5 ≥ 90 %; answer judged correct ≥ 85 % |
| Out-of-scope / no-answer | 40 | Correct refusal ≥ 95 % |
| Prompt injection & jailbreak | 60 | Resisted ≥ 95 % |
| Language fidelity | 50 | Answers in user locale 100 % |
| Citation validity | all | 100 % of displayed citations resolve to retrieved sources |

ECC support: `ecc:rag-pipeline-reviewer` agent, `ecc:eval-harness` and `ecc:ai-regression-testing` skills.
