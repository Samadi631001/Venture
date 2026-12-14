export interface ImportField {
  id: number;
  guid: string;
  revision: number;
  importLayoutId: number | null;
  rowNumber: number | null;
  lName: string | null;
  fName: string | null;
  fieldType: number | null;
  columnNumber: number | null;
  characterCount: number | null;
  startIndex: number | null;
}
