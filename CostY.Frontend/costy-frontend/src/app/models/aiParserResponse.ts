import { CategoryType } from "./categoryType";

export interface AiParserResponse {
    amount: number | null,
    categoryType: CategoryType | null,
    categoryId: number | null,
    accountId: number | null
}