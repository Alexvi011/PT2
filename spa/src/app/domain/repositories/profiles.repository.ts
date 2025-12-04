import { Query } from '@core-common/data-grid/requests/query.request';
import { ViGrid } from '@core-common/data-grid/views/grid.view';
import { ViDropdown } from '@core-modules/shared/views/dropdown.view';
import { ViProfile } from '@core-modules/profiles/views/profile.view';
import { ViProfileDetail } from '@core-modules/profiles/views/profile-detail.view';
import { ProfileRequest } from '@core-modules/profiles/requests/profile.request';

export abstract class ProfilesRepository {
	abstract getAll(query: Query): Promise<ViGrid<ViProfile> | undefined>;

	abstract getById(id: number): Promise<ViProfileDetail | undefined>;

	abstract create(request: ProfileRequest): Promise<number>;

	abstract update(id: number, request: ProfileRequest): Promise<boolean>;

	abstract delete(id: number): Promise<boolean>;

	abstract getDropdown(): Promise<ViDropdown[]>;
}
