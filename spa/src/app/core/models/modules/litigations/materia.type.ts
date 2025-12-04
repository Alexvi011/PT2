import { ViDropdown } from '../shared/views/dropdown.view';
import { SubjectKey } from './enums/subject.key';

export type MateriaType = {
	id: SubjectKey;
	tabs: ViDropdown[];
};
